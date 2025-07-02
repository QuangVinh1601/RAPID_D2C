app.controller('appCtrlPolicyAttachment_D2C', ['$filter', 'Upload', '$timeout', '$controller', '$rootScope', '$scope', '$http', '$compile', '_enum', '_service',
    function ($filter, Upload, $timeout, $controller, $rootScope,  $scope, $http, $compile, _enum, _service) {
        $controller('appCtrlPolicyAttachment', { $scope: $scope });


        $scope.isRunning = false;



        // --------------------------------------------------------------------------------------------------------------------------------
        // D2C Customization
        // 1.9.8.0 (2018-7-30)
        // 2.0.6.0 (2019-3-26)  Support eCorrespondence
        // 2.1.1.0 (2020-9-17)  Add Permission Policy_Attachment_SendEmail
        $scope.menuItemFormatter = function (row) {
            var items = _service.cxtMenuItemFormatter($scope.cxtMnu, row);

            // Check attachment record having comments as "ePolicy Document" or "eCorrespondence:"
            // and then allow to send the attachment to PH's email address
            if ($scope.syscfg.epolicy_send != undefined) {
                if (row > -1 && $scope.syscfg.epolicy_send) {
                    var cv = $scope[$scope.cvItemsName];
                    var rec = cv.items[row];
                    if (rec) {
                        var send_mode = $scope.getSendMode(rec.Comments);
                        if (send_mode !== 0) {

                            var header = null;
                            var pop_menu = $scope.popUpMenu_Send_eMail(send_mode);

                            // add Seperator
                            header = _enum.cxtMenuHeader.seperator;
                            items.unshift({ header: header });

                            // add Send eMail Menu item
                            var send_email = "<i class=\"fa fa-envelope\" style=\"padding-right: 7px; font-size: 1em;\" ></i>" + pop_menu;

                            // 2.1.1.0 (2020-9-17)
                            if ($scope.isEnableSendEmail() == true) {
                                header = _service.stringFormat(_enum.cxtMenuHeader.enable_item, send_email);
                                items.unshift({ header: header, action: "send_email", row: row, send_mode: send_mode });        // 2.0.6.0 (2019-3-26)
                            } else {
                                header = _service.stringFormat(_enum.cxtMenuHeader.disable_item, send_email);
                                items.unshift({ header: header });
                            }
                        }
                    }
                }
            }

            return items;
        };

        $scope.onClickContextMenu = function (s, e) {
            var action = s.selectedItem.action;
            var row = s.selectedItem.row;
            switch (action) {
                case "addnew":
                    $scope.onClickAddNew();
                    break;
                case "edit":
                    $scope.onClickUpdate(row);
                    break;
                case "delete":
                    $scope.onClickDelete(row);
                    break;
                case "send_email":
                    var send_mode = s.selectedItem.send_mode;
                    $scope.onClickSend_eMail(row, send_mode);
                    break;

            }
        };

        // 2.0.6.0 (2019-3-26)  Support eCorrespondence
        // 2.3.2.0 (2026-6-26)  Support e-Invoice
        $scope.popUpMenu_Send_eMail = function (send_mode) {
            var ret = null;
            switch (send_mode) {
                case 1:
                    ret = _service.loadResourceString("popup_menu_ePolicySend");
                    break;
                case 2:
                    ret = _service.loadResourceString("popup_menu_eCorrespondenceSend");
                    break;
                case 3:
                    ret = _service.loadResourceString("popup_menu_eInvoiceSend");
                    break;
            }
            return ret;
        }

        // 2.3.2.0 (2026-6-26)  Support e-Invoice
        $scope.getSendMode = function (comments) {          
            var ret = 0; // _enum.att_send.None;
            if (!_service.isNullOrWhitespace(comments)) {
                if (comments.indexOf(_service.loadResourceString("str_ePolicyDocument")) > -1) {
                    ret = 1; //_enum.att_send.ePolicy;
                } else if (comments.indexOf(_service.loadResourceString("str_eCorrespondence")) > -1) {
                    ret = 2;// _enum.att_send.eCorrespondence;
                } else if (comments.indexOf(_service.loadResourceString("str_eInvoice")) > -1) {
                    ret = 3;
                }
            }
            return ret;
        };

      


        // --------------------------------------------------------------------------------------------------------------------------------
        //

        // 2.0.6.0 (2019-3-26)  Support eCorrespondence
        // 2.3.2.0 (2026-6-26)  Support e-Invoice
        $scope.email = null;
        $scope.send_mode = null;
        $scope.msgSend_eMailDetails = null;
        $scope.eventRequestSendEmail = "policyattachment:request_send_email";

        // 2.0.6.0 (2019-3-26)  Support eCorrespondence
        $scope.onClickSend_eMail = function (row, send_mode) {

            var option = {
                row: row,
                send_mode: send_mode
            };

            var title = null;
            var content = null;
            if (send_mode == 1) {
                title =  'msg_title_Send_ePolicy';
                content = 'msg_msg_Confirm_Send_ePolicy';
            }
            else if (send_mode == 2) {
                title = 'msg_title_Send_eCorrespondence';
                content = 'msg_msg_Confirm_Send_eCorrespondence';
            }
            else if (send_mode == 3) {
                title = 'msg_title_Send_eInvoiceDocument';
                content = 'msg_msg_Confirm_Send_eInvoiceDocument';
            }

            $scope.$emit("messageBox:show",
            {
              clickAction1: $scope.eventRequestSendEmail,
              clickOption1: option,
              convert: true,
              icon: 'warning',
              title: title,
              content: content,
              button1: 'btn_Yes',
              button2: 'btn_No',
              style_btn1: '',
              style_btn2: ''
            });
        };

        $scope.$on($scope.eventRequestSendEmail, function (s, e) {
            if (e.row > -1) {

                $scope.email = null;
                $scope.send_mode = null;
                $scope.msgSend_eMailDetails = null;

                var cv = $scope[$scope.cvItemsName];
                var rec = cv.items[e.row];
                if (rec) {
                    $('html, body').css("cursor", "wait");      // 1.9.7.0 (2018-7-27)

                    // 2.1.5.0 (2021-8-27)
                    var data = {
                        rec: {
                            attachment_id: rec.PolicyAttachmentId,
                            policy_id: rec.PolicyId
                        }
                    };

                    $http({
                        method: 'POST',
                        url: 'PolicyAttachment/Get_eMailInfo',          // 2.0.6.0 (2019-3-26)
                        headers: $scope.tokenHeader,
                        data: data                                      // 2.1.5.0 (2021-8-27)
                    }).then(function (response) {
                        $('html, body').css("cursor", "auto");  // 1.9.7.0 (2018-7-27)

                        // 2.0.6.0 (2019-3-26)
                        var data = _service.decryptRecordFields(response.data);  // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection
                        if (data) {
                            $scope.email = data;
                            $scope.email.send_mode = e.send_mode;

                            $scope.send_mode = e.send_mode;

                            if (e.send_mode == 1) {
                                $scope.msgSend_eMailDetails = _service.loadResourceString("msg_msg_Send_ePolicy_Details");
                            }
                            else if (e.send_mode == 2) {
                                $scope.msgSend_eMailDetails = _service.loadResourceString("msg_msg_Send_eCorrespondence_Details");
                            }
                            else if (e.send_mode == 3) {
                                $scope.msgSend_eMailDetails = _service.loadResourceString("msg_msg_Send_eInvoiceDocument_Details");
                            }

                            _service.showPopup($scope.edit_send_email);     
                        }


                    }, function (response) {
                        $('html, body').css("cursor", "auto");  // 1.9.7.0 (2018-7-27)
                    });

                }

            }
        });

        // 2.0.6.0 (2019-4-8)
        $scope.isValidEmailFormat = function () {
            var ret = false;
            if ($scope.email) {
                if (typeof $scope.email.is_invalid_email !== 'undefined') {
                    ret = $scope.email.is_invalid_email;
                }
            }
            return ret;
        };

        // --------------------------------------------------------------------------------------------------------------------------------
        //
        $scope.onCancelSend = function () {
            _service.hidePopup($scope.edit_send_email);
        };

        $scope.onConfirmSend = function () {
            if ($scope.email) {

                $('html, body').css("cursor", "wait");      // 1.9.7.0 (2018-7-27)

                // 2.1.5.0 (2021-8-27)
                var data = {
                    rec: {
                        attachment_id: $scope.email.attachment_id,
                        policy_id: $scope.email.policy_id,
                        send_mode: $scope.email.send_mode
                    }
                };

                $http({
                    method: 'POST',
                    url: 'PolicyAttachment/Send_eMail',
                    headers: $scope.tokenHeader,
                    data: data                              // 2.1.5.0 (2021-8-27)
                }).then(function (response) {
                    $('html, body').css("cursor", "auto");  // 1.9.7.0 (2018-7-27)

                    var data = response.data;
                    if (data) {
                        if (!data.isOK) {
                            _service.promptMessageBox(data);
                        } else {

                            // Return Task Guid
                            // 2.1.4.0 (2021-7-14)
                            if (data.jwt) {
                                $scope.taskMonitor(null, data.jwt);
                                $scope.isRunning = true;
                            }
                            //if (data.guid) {
                            //    $scope.isRunning = true;
                            //    $scope.taskMonitor(data.guid);
                            //}

                        }
                    }


                }, function (response) {
                    $('html, body').css("cursor", "auto");  // 1.9.7.0 (2018-7-27)
                });

            }
        };
        

        // --------------------------------------------------------------------------------------------------------------------------------
        // SignalR Task Monitor

        // 2.1.4.0 (2021-7-14)
        // Task Monitor
        $scope.taskMonitor = function (guid, jwt) {
            $scope.update_isRunningTask(true);              // 2.0.1.0 (2018-8-21)
           // $.connection.hub.qs = "taskid=" + guid;
            if (jwt) {
                $.connection.hub.qs = "jwt=" + jwt;
            } else {
                $.connection.hub.qs = "taskid=" + guid;
            }

            $.connection.hub.logging = ($scope.hub_logging != undefined) ? $scope.hub_logging : false;
            $.connection.hub.start();
        }

        // 2.0.1.0 (2018-8-11) result of hub.client.update_progress is broadcasted from appCtrlPolicyBilling
        // Update Progress
        $rootScope.$on("policyattachment:hub_update_event", function (s, e) {

            var tps = e.tps;
            if (tps) {
                // Update last access time for SignalR
                $scope.updateTimeSignalR();

                // Update Progress 
                $scope.$apply();

                if (tps.isCompleted == true) {
                    $scope.update_isRunningTask(false);          // 2.0.1.0 (2018-8-21)
                    $.connection.hub.stop();
                    $scope.isRunning = false;

                    _service.hidePopup($scope.edit_send_email);
                    _service.promptMessageBox(tps);
                }
            }

        });


        // 2.1.1.0 (2020-9-22)
        $scope.getSendMode = function (comments) {
            var ret = 0; // _enum.att_send.None;
            if (!_service.isNullOrWhitespace(comments)) {
                if (comments.indexOf(_service.loadResourceString("str_ePolicyDocument")) > -1) {
                    ret = 1; //_enum.att_send.ePolicy;
                }
                else if (comments.indexOf(_service.loadResourceString("str_ePolicy")) > -1) {
                    ret = 1; //_enum.att_send.ePolicy;;
                }
                else if (comments.indexOf(_service.loadResourceString("str_eCorrespondence")) > -1) {
                    ret = 2;// _enum.att_send.eCorrespondence;
                }
                else if (comments.indexOf(_service.loadResourceString("str_eInvoice")) > -1) {
                    ret = 3;
                }
            }
            return ret;
        };

        // --------------------------------------------------------------------------------------------------------------------------
        // 2.1.1.0 (2020-9-17)
        $scope.isEnableSendEmail = function () {
            var ret = false;
            if ($scope.permAttSendEmail) {
                ret = $scope.permAttSendEmail.u;
            }
            return ret;
        };

        // 2.1.1.0 (2020-10-21)
        $scope.isUsePDFViewer = function () {
            var ret = false;
            if ($scope.syscfg.att_pdf_viewer !== undefined) {
                ret = $scope.syscfg.att_pdf_viewer;
            }
            return ret;
        };


        // --------------------------------------------------------------------------------------------------------------------------
        // 2.1.1.0 (2020-9-22)    Use PDFViewer but not support IE
        // 2.1.1.0 (2020-10-21)   
        $scope.onFileNameClick = function (id) {
            if ($scope.cvAttachment) {
                if ($scope.cvAttachment.items !== undefined) {
                    var lst = $filter('filter')($scope.cvAttachment.items, { PolicyAttachmentId: id }, true);
                    if (lst.length > 0) {
                        var rec = lst[0];
                        if (rec.FileName !== undefined && rec.Comments !== undefined) {
                            var ext = rec.FileName.substring(rec.FileName.lastIndexOf('.') + 1);
                            var send_mode = $scope.getSendMode(rec.Comments);
                            if (ext == 'pdf' && send_mode !== 0) {
                                // IE not supported for PDFViewer
                                if ($scope.IE_Version <= 11 && $scope.IE_Version > 0) {
                                    $scope.$emit("messageBox:show",
                                   {
                                       convert: true,
                                       icon: 'warning',
                                       title: 'msg_title_AttachmentFile',
                                       content: 'msg_msg_Attachment_PDFViewer_NotSupport_IE',
                                       button1: 'btn_OK',
                                       style_btn1: ''
                                   });
                                } else {
                                    if ($scope.isUsePDFViewer() == true)
                                        $scope.viewPDF(id);                 // Use PDFViewer
                                    else 
                                        $scope.downloadAttachment(id);      // Download File and View by OS Program.
                                }
                            } else {
                                if ($scope.isAllowDownload() == true) {
                                    $scope.downloadAttachment(id);          // Download File and View by OS Program.
                                } else {
                                    $scope.$emit("messageBox:show",
                                    {
                                        convert: true,
                                        icon: 'error',
                                        title: 'msg_title_AttachmentFile',
                                        content: 'msg_msg_AttachmentNotAllowDL',
                                        button1: 'btn_OK',
                                        style_btn1: ''
                                    });
                                }
                            }
                        }
                    }
                }
            }
        };

        // 2.1.1.0 (2020-9-22)  View PDF by PDF.js viewer
        $scope.viewPDF = function (id) {
            var url = $scope.mvcController + '/DownloadAndDecryptFile_GetToken';
            var data = { id: id };
            $http({
                method: 'POST',
                url: url,
                headers: $scope.tokenHeader,
                data: data
            })
            .then(function (response) {
                var data = _service.parseDateFormat(response.data);
                if (data.token) {
                    var url = window.location.origin + $scope.url.appPath + 'PdfViewer?token=' + data.token;
                    //   console.log(url);
                    var popup = window.open(encodeURI(url), 'Title', 'toolbar=no,status=no,resizable=1,scrollbars=1,menubar=no,location=no,width=' + screen.width + ',height=' + screen.height);
                    popup.moveTo(0, 0);
                    popup.resizeTo(screen.width, screen.height);
                } else {
                    _service.promptMessageBox(data);
                }
            })
            .finally(function () {

            });

        };


        // ---------------------------------------------------------------------------------------------------------------------------
        // STMB Attachment for Nomination Form
        // 2.1.1.0 (2020-11-2)
        $scope.att = {
            isNominationForm: false
        };

        $scope.strNominationForm = _service.loadResourceString("str_NominationForm").toLowerCase();

        $scope.onClickUpdate = function (row) {
            if (row > -1) {
                $scope.isEnabled.confirm = true;            // 1.9.2.0 (2018-4-19)   Bug Fix
                $scope.SubSelected = null;
                $scope.operMode = _enum.CRUD.Update;
                var cv = $scope[$scope.cvItemsName];
                $scope.SubSelected = cv.items[row];                 // Push Selected Item onto EditForm


                if ($scope.client.toLowerCase() == "stmb") {
                    $scope.att.isNominationForm = false;
                    if (typeof $scope.SubSelected.Comments == "string") {
                        $scope.att.isNominationForm = ($scope.SubSelected.Comments.toLowerCase().indexOf($scope.strNominationForm) > -1);
                    }
                }

                _service.showPopup($scope[$scope.editFormName]);

            }
        };

        $scope.doRequestAddNew = function (e) {
            // Load New Record with default value
            var params = {};
            params[$scope.master_index_key] = $scope.Selected[$scope.master_index_key];

            _service.ajax('GET', $scope.url.appPath, $scope.mvcController, "NewRecord", $scope.tokenHeader, params).then(function (data) {
                if (data) {
                    $scope.isEnabled.confirm = true;            // 1.9.2.0 (2018-4-19)   Bug Fix
                    $scope.operMode = _enum.CRUD.Create;

                    var rec = _service.parseDateFormat(_service.decryptRecordFields(data));    // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection
                    $scope.SubSelected = rec;

                    if ($scope.client.toLowerCase() == "stmb") {
                        $scope.att.isNominationForm = false;
                    }

                    _service.showPopup($scope[$scope.editFormName]);

                }
            });
        };


        $scope.onChangeNominationForm = function () {
            if ($scope.client.toLowerCase() == "stmb") {
                if (!$scope.att.isNominationForm) {
                    $scope.SubSelected.Comments = "";
                } else {
                    $scope.SubSelected.Comments = _service.loadResourceString("str_NominationForm");
                }
            }
        };

        $scope.onChangeComments = function () {
            if ($scope.client.toLowerCase() == "stmb") {
                if (typeof $scope.SubSelected.Comments == "string") {
                    $scope.att.isNominationForm = ($scope.SubSelected.Comments.toLowerCase().indexOf($scope.strNominationForm) > -1);
                }
            }
        };


    }]);
