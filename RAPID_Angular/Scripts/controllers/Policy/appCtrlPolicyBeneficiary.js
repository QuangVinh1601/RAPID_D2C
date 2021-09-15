
app.controller('appCtrlPolicyBeneficiary', ['$timeout','$filter', '$controller', '$scope', '$rootScope', '$http', '$compile', '_enum', '_service',
    function ($timeout, $filter, $controller, $scope, $rootScope, $http, $compile, _enum, _service)  {
        $controller('baseCtrlSubDataGrid', { $scope: $scope });

        // 1.9.4.0 (2018-5-31)  Bug fix : collectionView use "items" instead of "sourceCollection"

        $scope.cvBeneficiary = [];
        $scope.cvModifyBeneficiary = new wijmo.collections.CollectionView([]);      // Group Mode

        $scope.dgSetup = {
            height: "150px",
            selMode: "Row"
        };

        // Search Contact 
        $scope.SearchContact.control_name = ($scope.syscfg.benef_grpmode) ? "benef_grp" : "benef_indv";     // No need to "SearchContact."
        $scope.SearchContact.isEnabledAddMode = $scope.syscfg.benef_cns_show_addnew;                        // 1.9.2.0
        $scope.SearchContact.aDisabled = !$scope.permCnt.c;                                                 // 1.9.2.0

        $scope.dialogs.edit_beneficiary_grp = null;

        $scope.parent = $scope.$parent.$parent.$parent;  // navCtrl

        $scope.dgCtrlName = "dgBeneficiary";              //  Refer to ctrlName of gridWrapper 
        $scope.editFormName = "edit_beneficiary";         //  Refer to Edit Form Name

        $scope.operMode = _enum.CRUD.Read;

        $scope.mvcController = "PolicyBeneficiary";
        $scope.master_index_key = "PolicyId";
        $scope.index_key = "BeneficiaryId";


        // Context Menu
        $scope.cxtMnu = $scope.partial_beneficiary.cxtMnu;       //  Context Menu

        // -------------------------------------------------------------------------------------------------------
        $scope.SubSelected = {};            // Seleted Item from Sub datagrid

        $scope.newContact = null;           // 1.9.2.0 (2018-5-11)  Support Add New Contact


        // -------------------------------------------------------------------------------------------------------
        // Get Data
        $scope.eventGetData = "policybeneficiary:getdata";
        $scope.urlGetData = "PolicyBeneficiary/GetData";
        $scope.cvItemsName = "cvBeneficiary";

        $scope.setMsgTitleInsert = function () {
            var title = "msg_title_Insert_PolicyBeneficiary";
            var length = 0;
            if ($scope.cvBeneficiary.items) {
                length = $scope.cvBeneficiary.items.length;
            }
            if ($scope.syscfg.benef_grpmode && length > 0) {
                title = "msg_title_ModifyBeneficiary";
            }
            return title;
        };

        $scope.setMsgMsgInsert = function () {
            var msg = "msg_msg_Request_InsertRecord";
            var length = 0;
            if ($scope.cvBeneficiary.items) {
                length = $scope.cvBeneficiary.items.length;
            }
            if ($scope.syscfg.benef_grpmode && length > 0) {
                msg = "msg_msg_Request_ModifyRecord";
            }
            return msg;
        };

        // -------------------------------------------------------------------------------------------------------
        // Update 
        $scope.eventRequestUpdate = "policybeneficiary:request_update";
        $scope.titleUpdate = "msg_title_Update_PolicyInsured";
        $scope.msgUpdate = "msg_msg_Request_UpdateRecord_PolicyInsured";

        $scope.eventUpdate = "policybeneficiary:update";
        $scope.eventUpdateSR = "policybeneficiary:update:servicerequest";
        $scope.urlValidateAddNew = "PolicyBeneficiary/ValidateUpdate";
        $scope.urlUpdate = "PolicyBeneficiary/Update";

        // -------------------------------------------------------------------------------------------------------
        // Update 
        $scope.eventRequestUpdate = "policybeneficiary:request_update";
        $scope.titleUpdate = "msg_title_Update_PolicyInsured";
        $scope.msgUpdate = "msg_msg_Request_UpdateRecord_PolicyInsured";

        $scope.eventUpdate = "policybeneficiary:update";
        $scope.eventUpdateSR = "policybeneficiary:update:servicerequest";
        $scope.urlValidateUpdate = "PolicyBeneficiary/ValidateUpdate";
        $scope.urlUpdate = "PolicyBeneficiary/Update";

        // 1.9.7.0 (2018-7-23)
        // Click Update
        $scope.onClickUpdate = function (row) {
            if (row > -1) {
                $scope.newContact = null;
                $scope.isEnabled.confirm = true;            // 1.9.2.0 (2018-4-19)   Bug Fix
                $scope.SubSelected = null;
                $scope.operMode = _enum.CRUD.Update;
                var cv = $scope[$scope.cvItemsName];
                $scope.SubSelected = cv.items[row];                 // Push Selected Item onto EditForm
                _service.showPopup($scope[$scope.editFormName]);

            }
        };

        // -------------------------------------------------------------------------------------------------------
        // Add New 
        $scope.eventRequestAddNew = "policybeneficiary:request_addnew";
        $scope.titleAddNew = "msg_title_Insert_PolicyBeneficiary";
        $scope.msgAddNew = "msg_msg_Request_InsertRecord";

        $scope.eventAddNew = "policybeneficiary:addnew";
        $scope.eventAddNewSR = "policybeneficiary:addnew:servicerequest";
        $scope.urlValidateAddNew = "PolicyBeneficiary/ValidateAddNew";
        $scope.urlAddNew = "PolicyBeneficiary/AddNew";

        $scope.onClickAddNew = function () {
            // Group Mode
            if ($scope.syscfg.benef_grpmode) {
                $scope.titleAddNew = $scope.setMsgTitleInsert();
                $scope.msgAddNew = $scope.setMsgMsgInsert();
            }

            $scope.$emit("messageBox:show",
            {
               clickAction1: $scope.eventRequestAddNew,
               clickOption1: null,
               convert: true,
               icon: 'warning',
               title: $scope.titleAddNew,
               content: $scope.msgAddNew,
               button1: 'btn_Yes',
               button2: 'btn_No',
               style_btn1: '',
               style_btn2: ''
            });
        };

        $scope.requestAddNew = function (e) {
            $scope.doRequestAddNew(e);
        };

        $scope.doRequestAddNew = function (e) {
            // Group Mode
            if ($scope.syscfg.benef_grpmode) {
                $scope.doRequestAddNew_Grp();
            } else {
                $scope.doRequestAddNew_Indv();
            }
        };

        // Individual Mode
        $scope.doRequestAddNew_Indv = function () {
            // Load New Record with default value
            var params = {};
            params[$scope.master_index_key] = $scope.Selected[$scope.master_index_key];


            $scope.newContact = null;       // 1.9.7.0 (2018-7-23)

            _service.ajax('GET', $scope.url.appPath, $scope.mvcController, "NewRecord", $scope.tokenHeader, params).then(function (data) {
                if (data) {
                    $scope.operMode = _enum.CRUD.Create;
                    var rec = _service.parseDateFormat(_service.decryptRecordFields(data));  // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection 
                    $scope.SubSelected = rec;
                    _service.showPopup($scope[$scope.editFormName]);
                }
            });

        };

        // Group Mode
        $scope.doRequestAddNew_Grp = function () {
            $scope.showEdit_Beneficiary_GrpEdit();
        };

        $scope.showEdit_Beneficiary_GrpEdit = function() {
            // Remove previous data
            $scope.SubSelected = null;
            $scope.editItem.options = [];
            if ($scope.cvModifyBeneficiary.items.length > 0) {
                $scope.cvModifyBeneficiary.items.length = 0;
                if (typeof $scope.cvModifyBeneficiary.refresh !== "undefined")                      // 1.9.3.0 (2018-5-30)
                    $scope.cvModifyBeneficiary.refresh();
            }
            $scope.edit_beneficiary_grp.show(true);

            // 2.1.1.0 (2021-1-19)
            $timeout(function () {
              document.getElementById("grp-add-btn").focus();
            }, 200);

        };

        // -----------------------------------------------------------------------------------------------
        // Item Formatter
        $scope.dgItemFormatter = function (panel, r, c, cell) {
            // InsuredName has hyperlink.
            if (panel.cellType == wijmo.grid.CellType.Cell) {
                var col = panel.columns[c];
                if (col._binding._path == 'BeneficiaryName') {
                    var def = $scope.partial_beneficiary.dgc.filter(function (x) { return x.binding == 'BeneficiaryName' });
                    if (def[0]) {
                        if (def[0].href == true) {
                            var id = $scope.cvBeneficiary._view[r].ContactId;
                            cell.innerHTML = "<div><a ng-click='onContactClick(" + id + ")'>" + cell.innerHTML + "</a></div>";
                            $compile(cell)($scope);   // link element to $scope and then ng-click will work.   
                        }
                    }
                } else if (col._binding._path == 'TerminationDate') {
                    $(cell).addClass("grid-col-red-text");
                }
            }
        }

        // 2.1.5.0 (2021-9-2)
        $scope.onContactClick = function (id) {
            var qs = "id=" + id;
            $scope.LocHrefWithToken(qs, "Contact");
        }
     
        // ---------------------------------------------------------------------------------------------
        // Validate
        $scope.validate = function (urlValidate, nextevent) {

            $('html, body').css("cursor", "wait");      // 1.9.7.0 (2018-7-27)

            var data = null;
            if ($scope.syscfg.benef_grpmode) {
                // Group Mode
                data = {
                    rec1: _service.encryptRecordFieldsList($scope.cvModifyBeneficiary.items),    // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection
                    rec2: $scope.editItem.options
                };
            } else {
                // Individual Mode
                data = {
                    rec1: _service.encryptRecordFields($scope.SubSelected)  // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection
                };
            }
            $http({
                method: 'POST',
                url: urlValidate,
                headers: $scope.tokenHeader,
                data: data
            }).then(function (response) {
                $('html, body').css("cursor", "auto");  // 1.9.7.0 (2018-7-27)
                $scope.callback_Validate(response.data, nextevent);
            }, function (response) {
                $('html, body').css("cursor", "auto");  // 1.9.7.0 (2018-7-27)
            });
        }

        $scope.callback_Validate = function (data, nextevent) {

            if (data.options) {
                if(data.options.length > 0)
                   $scope.editItem.options = $scope.editItem.options.concat(data.options);
            }

            if (!data.isOK) {
                _service.promptMessageBox(data);
            } else {
                var e = {};
                e.event = nextevent;
                $scope.$emit("tranEffDtDlg:show", e);
            }
        }

        // ------------------------------------------------------------------------------------------------------
        // Save
        $scope.save = function (successEvent) {
            // Invoke Customer Service
            var e = {
                event: successEvent,
                servicetype: $scope.partial_beneficiary.sr.type,
                servicesubtype: $scope.partial_beneficiary.sr.subtype
            };
            $rootScope.$broadcast("policyservicerequest:request_addnew", e);
        };

        // ------------------------------------------------------------------------------------------------------
        // Save SR
        $scope.saveSR  = function(urlSave, e) {
            $scope.isRunning = true;

            var data =
            {
                rec1: _service.encryptRecordFields($scope.SubSelected),         // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection
                rec2: {
                    new_cnt: _service.encryptRecordFields($scope.newContact),   // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection
                    sr: e
                }
            };
            // Update Transaction Effective Date
            if ($scope.transEffDtDlg.date) {
                data.rec1.C_TransEffDate = $scope.transEffDtDlg.date;
            }

            $('html, body').css("cursor", "wait");      // 1.9.7.0 (2018-7-27)


            $http({
                method: 'POST',
                url: urlSave,
                headers: $scope.tokenHeader,
                data: data
            }).then(function (response) {
                $('html, body').css("cursor", "auto");  // 1.9.7.0 (2018-7-27)
                $scope.callback_Action(response.data);      // Generic CallBack Handle
                $scope.isRunning = false;
            }, function (response) {
                $('html, body').css("cursor", "auto");  // 1.9.7.0 (2018-7-27)
            });
        }

        // ---------------------------------------------------------------------------------------------
        // CallBack Action
        $scope.callback_Action = function (data) {

            if (!data.isOK) {
                _service.promptMessageBox(data);
            }

            var params = {};
            params[$scope.master_index_key] = $scope.SubSelected[$scope.master_index_key];

            var option = null;
            if (angular.equals($scope.operMode, _enum.CRUD.Update)) {
                option = { id: $scope.SubSelected[$scope.index_key], field: $scope.index_key };
            }

            $scope.getData(params, option);

            if (!angular.equals($scope.operMode, _enum.CRUD.Delete)) {
                if ($scope.syscfg.benef_grpmode) 
                    $scope.edit_beneficiary_grp.hide();
                else
                   _service.hidePopup($scope[$scope.editFormName]);
            }


            if (data.selected)
                _service.updateMasterSelected($scope, $scope.parent, _service.decryptRecordFields(data.selected));  // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection

            _service.initStage($scope, $scope.parent);

            $scope.operMode = _enum.CRUD.Read;

        };

        // ---------------------------------------------------------------------------------------------
        // Search Contact

        // 2.0.11.0 (2019-12-10)  Update Contact 
        $scope.onContactSelected = function (contact) {
            $scope.updateContact(contact, false);
        };

        // 1.9.2.0   (2018-5-8)
        // 2.0.10.0  (2019-12-10)  Support to insert full contact information   
        $scope.onContactAdded = function (contact) {
            $scope.updateContact(contact, true);
        };

        // 2.0.11.0 (2019-12-10)  Update Contact 
        $scope.updateContact = function (contact, addmode) {
            if (contact) {
                $scope.SubSelected.ContactId = addmode ? -1 : contact.ContactId;
                $scope.SubSelected.BeneficiaryName = contact.WholeName;
                $scope.SubSelected.IntegrationId = contact.IntegrationId;
                $scope.SubSelected.AlternativeId = contact.AlternativeId;
                $scope.SubSelected.BirthDate = contact.BirthDate;
                $scope.SubSelected.Age = contact.Age;

                // For Group Mode 
                // Also update Address
                if ($scope.syscfg.benef_grpmode) {
                    var address = ((_service.isNullOrWhitespace(contact.Address1)) ? " " : contact.Address1) + " " +
                              ((_service.isNullOrWhitespace(contact.Address2)) ? " " : contact.Address2) + " " +
                              ((_service.isNullOrWhitespace(contact.Address3)) ? " " : contact.Address3) + " " +
                              ((_service.isNullOrWhitespace(contact.Address4)) ? " " : contact.Address4) + " " +
                              ((_service.isNullOrWhitespace(contact.PostCode)) ? " " : contact.PostCode) + " ";

                    $scope.SubSelected.Address = address.trim();
                }

                if (addmode) {
                    $scope.newContact = contact;                // Store New Contact
                }

            }
        }

        // ----------------------------------------------------------------------------------------------
        // 1.9.2.0 (2018-5-11)
        // Individual Edit Mode

        // ADD NEW
        // 1) ConfirmAddNew 
        $scope.confirmAddNew = function () {
            $scope.validate($scope.urlValidateAddNew, $scope.eventAddNew);
        }
       
        // 2) Save AddNew
        $scope.addNew = function (e) {
            $scope.save($scope.eventAddNewSR);
        };

        // 3) Save AddNew (Service Request)
        $scope.addNewSR = function (e) {
            $scope.saveSR($scope.urlAddNew, e);
        };

        // 1.9.7.0 (2018-7-23)
        // SAVE
        // 1)  ConfirmUpdate
        $scope.confirmUpdate = function () {
            $scope.validate($scope.urlValidateUpdate, $scope.eventUpdate);
        };

        // 2)  Save Update
        $scope.update = function (e) {
            $scope.save($scope.eventUpdateSR);
        };

        // 3) Save AddNew (Service Request)
        $scope.updateSR = function (e) {
            $scope.saveSR($scope.urlUpdate, e);
        };

        // ---------------------------------------------------------------------------------------------
        // Group Edit Mode
    
        // 2.1.1.0 (2021-1-20)
        $scope.countExistRecord = function () {
            var count = 0;
            if ($scope.cvBeneficiary.items) {
                var ex_item = $scope.cvBeneficiary.items.filter(function (x) {
                    return !x.TerminationDate;
                });
                count = ex_item.length;
            }
            return count;
        };

        $scope.countModifyRecord = function () {
            var count = 0;
            if ($scope.cvModifyBeneficiary.items) {
                if ($scope.cvModifyBeneficiary.items.length > 0) {
                    count = $scope.cvModifyBeneficiary.items.length;
                }
            }
            return count;
        };

        $scope.isModify = function () {
            var is_mod = false;
            if ($scope.cvBeneficiary.items) {
                if ($scope.cvBeneficiary.items.length > 0 && $scope.syscfg.benef_grpmode) {
                    is_mod = true;
                }
            }
            return is_mod;
        };

        $scope.dgSelectionChanged_Grp = function (s, e) {
            if (e) {
                if ($scope.cvModifyBeneficiary) {
                    $scope.SubSelected = $scope.cvModifyBeneficiary.items[e._rng._row];
                }
            }
        }

        $scope.$watchCollection('SubSelected', function (newVal, oldVal, scope) {
            if ($scope.syscfg.benef_grpmode) {
                $scope.cvModifyBeneficiary.refresh();
            }
        });

        // -----------------------------------------------------------------------------------------------
        // Terminate Record (Group)
        // 2.1.1.0 (2021-1-20)
        $scope.terminate_Grp = function () {
            $scope.$emit("messageBox:show",
            {
                clickAction1: 'policybeneficiary:grp_edit:terminate',  
                clickOption1: null,
                convert: true,
                icon: 'warning',
                title: 'msg_title_Update_PolicyBeneficiary',
                content: 'msg_msg_Beneficiary_Terminate_Nominees',
                button1: 'btn_Yes',
                button2: 'btn_No',
                style_btn1: '',
                style_btn2: ''
            });
        };

        // Invoke Trans Date Box
        $scope.$on('policybeneficiary:grp_edit:terminate', function (s, e) {
            var e = {
                event: 'policybeneficiary:grp_edit:terminate:cs'
            };
            $scope.$emit("tranEffDtDlg:show", e);
        });

        // Invoke Customer Service
        $scope.$on('policybeneficiary:grp_edit:terminate:cs', function (s, e) {
            var e = {
                event: "policybeneficiary:grp_edit:terminate:save",
                servicetype: $scope.partial_beneficiary.sr.type,
                servicesubtype: $scope.partial_beneficiary.sr.subtype
            };
            $rootScope.$broadcast("policyservicerequest:request_addnew", e);
        });

        // Save Terminate
        $scope.$on("policybeneficiary:grp_edit:terminate:save", function (s, e) {
            $scope.isRunning = true;

            $('html, body').css("cursor", "wait");      // 1.9.7.0 (2018-7-27)

            // Trick
            if ($scope.cvBeneficiary.items.length > 0)
                $scope.SubSelected = $scope.cvBeneficiary.items[0];

            var data = {
                rec1: _service.encryptRecordFieldsList($scope.cvBeneficiary.items),     // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection
                rec2: e,
                rec3: $scope.transEffDtDlg.date
            };

            $http({
                method: 'POST',
                url: "PolicyBeneficiary/GrpTerminate",
                headers: $scope.tokenHeader,
                data: data
            }).then(function (response) {
                $scope.isRunning = false;
                $('html, body').css("cursor", "auto");      // 1.9.7.0 (2018-7-27)
                $scope.callback_Action(response.data);      // Generic CallBack Handle
            }, function (response) {
                $scope.isRunning = false;
                $('html, body').css("cursor", "auto");      // 1.9.7.0 (2018-7-27)
            });
        });


        // -----------------------------------------------------------------------------------------------
        // Add Record (Group)
        $scope.is_grp_addrec = false;
        $scope.addRecord_Grp = function () {

            $scope.is_grp_addrec = true;
            var params = { policyId: $scope.Selected.PolicyId };

            _service.ajax('GET', $scope.url.appPath, $scope.mvcController, "NewRecord_Grp", $scope.tokenHeader, params).then(function (data) {
                if (data) {
                    if (data.data) {

                        // some trick to scroll back first row/column that is for IE 
                        if ($scope.dialogs.edit_beneficiary_grp && $scope.cvModifyBeneficiary.items.length == 0) {
                            $scope.dialogs.edit_beneficiary_grp.scrollIntoView(0, 0);
                        }

                        var rec = _service.parseDateFormat(_service.decryptRecordFields(data.data));        // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection
                        $scope.cvModifyBeneficiary.items.push(rec);
                        if (typeof $scope.cvModifyBeneficiary.refresh !== "undefined")                      // 1.9.3.0 (2018-5-30)
                            $scope.cvModifyBeneficiary.refresh();
                        if (typeof $scope.cvModifyBeneficiary.moveCurrentTo !== "undefined")                 // 1.9.3.0 (2018-5-30)
                            $scope.cvModifyBeneficiary.moveCurrentTo(rec);
                   
                    }
                }

                $scope.is_grp_addrec = false;

            });

        };
       
        // -----------------------------------------------------------------------------------------------
        // Remove Record (Group)
        $scope.removeRecord_Grp = function () {
            if ($scope.SubSelected && $scope.cvModifyBeneficiary.items) {
                var i = $scope.cvModifyBeneficiary.items.lastIndexOf($scope.SubSelected);
                if (i > -1) {
                    $scope.cvModifyBeneficiary.items.splice(i, 1);
                    if (typeof $scope.cvModifyBeneficiary.refresh !== "undefined")                      // 1.9.3.0 (2018-5-30)
                        $scope.cvModifyBeneficiary.refresh();

                    if ($scope.cvModifyBeneficiary.currentItem) {
                        $scope.SubSelected = $scope.cvModifyBeneficiary.currentItem
                    } else {
                        $scope.SubSelected = [];
                    }

                }
            }
        }

        // ----------------------------------------------------------------------------------------------
        // Cancel Button (Group)
        $scope.onClickCancel_Grp = function (s, e) {

            // Hide Contact Search Box
            $scope.hidePopupControls();


            // Refresh Data
            if (angular.equals($scope.operMode, _enum.CRUD.Create)) {
                var params = {};
                params[$scope.master_index_key] = $scope.SubSelected[$scope.master_index_key];
                $scope.getData(params);
            }
        
            $scope.edit_beneficiary_grp.hide();
            $scope.operMode = _enum.CRUD.Read;
        };

        // ----------------------------------------------------------------------------------------------
        // Confirm Button (Group)
        $scope.onClickConfirm_Grp = function (s, e) {
            $scope.validate("PolicyBeneficiary/ValidateGrpEdit", "policybeneficiary:grp_edit:servicerequest");
        };

        $scope.$on("policybeneficiary:grp_edit:servicerequest", function (s, e) {
            // Invoke Customer Service
            var e = {
                event: "policybeneficiary:grp_edit:save",
                servicetype: $scope.partial_beneficiary.sr.type,
                servicesubtype: $scope.partial_beneficiary.sr.subtype
            };
            $rootScope.$broadcast("policyservicerequest:request_addnew", e);
        });

        $scope.$on("policybeneficiary:grp_edit:save", function (s, e) {
            $scope.isRunning = true;
            $('html, body').css("cursor", "wait");      // 1.9.7.0 (2018-7-27)

            var data = {
                rec1: _service.encryptRecordFieldsList($scope.cvModifyBeneficiary.items),      // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection
                rec2: e,
                rec3: $scope.transEffDtDlg.date
            };

            $http({
                method: 'POST',
                url: "PolicyBeneficiary/GrpEdit",
                headers: $scope.tokenHeader,
                data: data
            }).then(function (response) {
                $scope.isRunning = false;
                $('html, body').css("cursor", "auto");      // 1.9.7.0 (2018-7-27)
                $scope.callback_Action(response.data);      // Generic CallBack Handle
            }, function (response) {
                $scope.isRunning = false;
                $('html, body').css("cursor", "auto");      // 1.9.7.0 (2018-7-27)
            });
        });

        // ----------------------------------------------------------------------------------------------
        // 2.0.6.0 (2019-3-21) 
        $scope.onBeneficiaryTypeChange = function () {
           
        };

        // 2.0.6.0 (2019-3-21)
        // 2.1.0.0 (2020-8-25)
        $scope.getBeneficiaryTypeKey = function (value) {
            var key = null;
            if ( typeof value === 'string' && $scope.lov_beneficiarytype) {
                var lst = $filter('filter')($scope.lov_beneficiarytype, function (x) {         // case insensitive
                    var ret = false;
                    if (x) {
                        if (x.value) {
                            ret = (x.value.toLowerCase() == value.toLowerCase());
                        }
                    }
                    return ret;
                });
                if (lst.length > 0)
                    key = lst[0].key;
            }
            return key;
        };

        // 2.0.6.0 (2019-3-21) 
        $scope.isEnableBenefPerct = function () {
            return true;
        };

        // ----------------------------------------------------------------------------------------------
        // Init Event Listener
        $scope.initEvtListener();

}]);


