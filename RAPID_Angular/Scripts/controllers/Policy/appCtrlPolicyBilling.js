app.controller('appCtrlPolicyBilling', ['$filter', '$controller', '$scope', '$rootScope', '$http', '$compile', '_enum', '_service',
    function ($filter, $controller, $scope, $rootScope, $http, $compile, _enum, _service) {
        $controller('baseCtrlSubDataGrid', { $scope: $scope });

        // 1.9.4.0 (2018-5-31)  Bug fix : collectionView use "items" instead of "sourceCollection"

        // -----------------------------------------------------------------------------------------------
        // Paid Debit Refund
        $scope.cvPaidDebit = [];
        $scope.dgColumns_PaidDebit = [];
        $scope.dgPaidDebit = null;
        $scope.dgSetup_PaidDebit = {
            height: "175px",
            selMode: "Row"
        };

        $scope.billingStatus = "";
        $scope.billingOptions = [];


        // Search Contact 
        $scope.SearchContact.control_name = "billing";    // No need to "SearchContact."


        // -----------------------------------------------------------------------------------------------
        // Local Controller Scope Variables
        $scope.cvBilling = [];
        $scope.dgBilling = null;                      // Please declare this here, otherwise selectGridRecordByIdx() not work    


        $scope.action = {
            event: null
        };

        $scope.isRunning = false;

        // -------------------------------------------------------------------------------------------------------
        $scope.dgSetup = {
            height: "275px",
            selMode: "Row"
        };

        // Edit Form Button. Always Enable.
        $scope.isEnabled = {
            confirm: true,
            cancel: true
        };

        $scope.parent = $scope.$parent.$parent.$parent;  // navCtrl

        $scope.dgCtrlName = "dgBilling";              //  Refer to ctrlName of gridWrapper 
        $scope.editFormName = "edit_billing";         //  Refer to Edit Form Name

        $scope.operMode = _enum.CRUD.Read;

        $scope.mvcController = "PolicyBilling";
        $scope.master_index_key = "PolicyId";
        $scope.index_key = "BillingId";

        // -------------------------------------------------------------------------------------------------------
        $scope.SubSelected = {};            // Seleted Item from Sub datagrid

        // -------------------------------------------------------------------------------------------------------
        // Get Data 
        $scope.eventGetData = "policybilling:getdata";
        $scope.urlGetData = "PolicyBilling/GetData";
        $scope.cvItemsName = "cvBilling";          // Refer to CollectionView



        // Add New 
        $scope.eventRequestAddNew = "policybilling:request_addnew";
        $scope.titleAddNew = "msg_title_Insert_Billing";
        $scope.msgAddNew = "msg_msg_Request_InsertRecord";

        $scope.urlValidateAddNew = "PolicyBilling/ValidateAddNew";
        $scope.urlAddNew = "PolicyBilling/AddNew";

        // Update
        //  $scope.urlValidateUpdate = "ContactServiceRequests/ValidateAddNewOrUpdate";
        //  $scope.urlUpdate = "ContactServiceRequests/Update";


        //// Delete
        //$scope.eventRequestDelete = "contactservicerequest:request_delete";
        //$scope.titleDelete = "msg_title_Delete_ServiceRequest";
        //$scope.msgDelete = "msg_msg_Request_DeleteRecord";

        //$scope.eventDelete = "contactservicerequest:delete";
        //$scope.urlDelete = "ContactServiceRequests/Delete";


        // Context Menu
        $scope.cxtMnu = $scope.partial_billing.cxtMnu;       //  Context Menu

        // ----------------------------------------------------------------------------------------------
        // Init Event Listener
        $scope.initEvtListener();

        // -----------------------------------------------------------------------------------------------
        // Add New
        $scope.doRequestAddNew = function (e) {

             $('html, body').css("cursor", "wait");          // 1.9.7.0 (2018-7-27)

            // Load New Record with default value
            var params = {};
            params[$scope.master_index_key] = $scope.Selected[$scope.master_index_key];

            _service.ajax('GET', $scope.url.appPath, $scope.mvcController, "NewRecord", $scope.tokenHeader, params).then(function (data) {
               
                if (data) {
                    if (data.data) {

                        if (data.dgc) {
                            $scope.dgColumns_PaidDebit = data.dgc;
                        }
                        if (data.paid_debit) {
                            _service.decryptFields(data.paid_debit);    // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection
                            var paid_debit = _service.parseDateFormat(data.paid_debit);
                            $scope.cvPaidDebit = new wijmo.collections.CollectionView(paid_debit);

                        }

                        // Data
                        $scope.operMode = _enum.CRUD.Create;
                        data = _service.parseDateFormat(_service.decryptRecordFields(data.data));    // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection 
                        $scope.SubSelected = data;

                        $scope.billingOptions = [];              // Reset Billing Options

                        $scope.onBillingTypeChanged();          // Init 

                        _service.showPopup($scope[$scope.editFormName]);


                    }
                }

                 $('html, body').css("cursor", "auto");      // 1.9.7.0 (2018-7-27)
            });
        };

        $scope.confirmAddNew = function () {
            $scope.validate($scope.urlValidateAddNew, $scope.urlAddNew);
        };

        // --------------------------------------------------------------------------------------------------
        // 1.9.2.0 (2018-5-10)   Void Billing Record
        $scope.eventRequestVoid = "policybilling:request_void";

        $scope.hasVoid = function () {
            var ret = false;
            if ($scope.SubSelected){
                if ($scope.SubSelected.RebillFlag) {
                    if ($scope.isBillingType($scope.SubSelected.BillingType, "IDX_INVOICETYPE_CREDIT-ADJUSTMENT") ||
                        $scope.isBillingType($scope.SubSelected.BillingType, "IDX_INVOICETYPE_DEBIT-ADJUSTMENT")) {
                        ret = true;
                    }
                }
            }
            return ret;
        };

        $scope.onClickVoid = function () {

            $scope.$emit("messageBox:show",
            {
                clickAction1: $scope.eventRequestVoid,
                clickOption1: null,                         
                convert: true,
                icon: 'warning',
                title: 'msg_title_Void_Billing',
                content: 'msg_msg_Confirm_Void_Billing',
                button1: 'btn_Yes',
                button2: 'btn_No',
                style_btn1: '',
                style_btn2: ''
            });
        };

        $scope.$on($scope.eventRequestVoid, function (s, e) {

            $('html, body').css("cursor", "wait");          // 1.9.7.0 (2018-7-27)

            $scope.isRunning = true;
            var data = {
                rec1: _service.encryptRecordFields($scope.SubSelected)  // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection
            };
            $http({
                method: 'POST',
                url: 'PolicyBilling/Void',
                headers: $scope.tokenHeader,
                data: data          // 
            }).then(function (response) {
                $('html, body').css("cursor", "auto");      // 1.9.7.0 (2018-7-27)
                $scope.isRunning = false;
                $scope.callback_Action(response.data);      // Generic CallBack Handle
            }, function (response) {
                $('html, body').css("cursor", "auto");      // 1.9.7.0 (2018-7-27)
            });
        });

        // -------------------------------------------------------------------------------------------------
        // Billing Type Change
        $scope.onBillingTypeChanged = function () {
            // This is overriden by devired controller.

            //// Refresh Edit form position at center.
            //if ($scope.editFormName)
            //    $scope[$scope.editFormName].invalidate(false);
        };

        // --------------------------------------------------------------------------------------------------
        // isBillingType
        // 2.1.0.0 (2020-8-25)
        $scope.isBillingType = function (v, k) {
            var ret = false;
            if (v && k && $scope.lov_billingtype_all) {
                var lst = $filter('filter')($scope.lov_billingtype_all, function (x) {         // case insensitive
                    var ret = false;
                    if (x && v && k) {
                        if (x.value && x.key) {
                            ret = (x.value.toLowerCase() == v.toLowerCase()) &&
                              (x.key.toLowerCase() == k.toLowerCase());
                        }
                    }
                    return ret;
                });
                if (lst.length > 0) {
                    ret = true;
                }
            }
            return ret;
        }

        // -----------------------------------------------------------------------------------------------
        // Common Private fuction
        // Prepare Data
        $scope.getBillingData = function () {
            var rec1 = _service.encryptRecordFields($scope.SubSelected);  // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection
            var items = null;
            if ($scope.cvPaidDebit.items) {
                var data = $scope.cvPaidDebit.items;
                if (data.length > 0) {
                    var lst = $filter('filter')(data, { IsRefunded: true }, true);
                    if (lst.length > 0)
                        items = lst;
                }
            }
            items = _service.encryptRecordFieldsList(items);            // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection
            var rec2 = { items: items, options: $scope.billingOptions };
            var data = { rec1: rec1, rec2: rec2 };
            return data;
        };

            
        // Validate
        $scope.validate = function (urlValidate, urlSave) {

            $('html, body').css("cursor", "auto");  // 1.9.7.0 (2018-7-27)
            $scope.isRunning = true;                // 2.0.11.0 (2019-12-16)
            $scope.billingStatus = _service.loadResourceString("str_VerifyingData");  // 2.0.11.0 (2019-12-13)
            $http({
                method: 'POST',
                url: urlValidate,
                headers: $scope.tokenHeader,
                data: $scope.getBillingData()
            }).then(function (response) {
                $scope.isRunning = false;               // 2.0.11.0 (2019-12-16)
                $scope.billingStatus = null;            // 2.0.11.0 (2019-12-16)
                $('html, body').css("cursor", "auto");  // 1.9.7.0 (2018-7-27)
                $scope.callback_Validate(response.data, urlSave);
            }, function (response) {
                $scope.isRunning = false;               // 2.0.11.0 (2019-12-16)
                $scope.billingStatus = null;            // 2.0.11.0 (2019-12-16)
                $('html, body').css("cursor", "auto");  // 1.9.7.0 (2018-7-27)
            });
        }

        $scope.callback_Validate = function (data, urlSave) {
            if (!data.isOK) {
                _service.promptMessageBox(data);
            } else {
                $scope.save($scope.urlAddNew);
            }
        }

        // Save
        $scope.save = function (urlSave) {

            $('html, body').css("cursor", "wait");      // 1.9.7.0 (2018-7-27)
            $scope.signalr_taskid = null;               // 2.0.1.0 (2018-8-11)
            $scope.billingStatus = _service.loadResourceString("str_InsertingBillingRecord_InProgress");  // 2.0.11.0 (2019-12-13)
            $scope.isRunning = true;                // 2.0.11.0 (2019-12-16)
            $http({
                method: 'POST',
                url: urlSave,
                headers: $scope.tokenHeader,
                data: $scope.getBillingData()
            }).then(function (response) {

                $('html, body').css("cursor", "auto");  // 1.9.7.0 (2018-7-27)

                // Return Task Guid
                var data = response.data;
                if (data.guid) {
                    $scope.isRunning = true;
                    $scope.signalr_taskid = data.guid;   // 2.0.1.0 (2018-8-11)
                    //$scope.taskMonitor(data.guid);
                    $scope.taskMonitor(null, data.jwt);
                } else {
                    $scope.isRunning = false;                // 2.0.11.0 (2019-12-16)
                }
            }, function (response) {
                $('html, body').css("cursor", "auto");  // 1.9.7.0 (2018-7-27)
                $scope.isRunning = false;                // 2.0.11.0 (2019-12-16)
                $scope.billingStatus = null;
            });
        }

        // ------------------------------------------------------------------------------------------------------
        // SignalR Task Monitor
        //
        // 2.0.1.0 (2018-8-11)      Workaround if more than one controller using signalr hub at same page
        //                          (For example, Billing and attachment use signalr hub)
        // 2.0.1.0 (2018-8-22)      Add Debug Log and handle reconnect


        $scope.signalr_taskid = null;                   // 2.0.1.0 (2018-8-11)

        // 2.1.4.0 (2021-7-14)
        // Task Monitor
        $scope.taskMonitor = function (guid, jwt) {
            $scope.update_isRunningTask(true);              // 2.0.1.0 (2018-8-21)
            //$.connection.hub.qs = "taskid=" + guid;
            if (jwt) {
                $.connection.hub.qs = "jwt=" + jwt;
            } else {
                $.connection.hub.qs = "taskid=" + guid;
            }

            $.connection.hub.logging = ($scope.hub_logging != undefined) ? $scope.hub_logging : false;
            $.connection.hub.start();
        }

        // Update Progress
        $.connection.rapidTaskHub.client.update_progress = function (connectionid, taskid, tps) {

            // 2.0.1.0 (2018-8-11)
            if ($scope.signalr_taskid == taskid) {

                // Update last access time for SignalR
                $scope.updateTimeSignalR();

                // Update Progress 
                $scope.billingStatus = tps.progressDescription;
                $scope.$apply();

                if (tps.isCompleted == true) {

                    $scope.update_isRunningTask(false);         // 2.0.1.0 (2018-8-21)
                    $.connection.hub.stop();
                    $scope.isRunning = false;
                    $scope.signalr_taskid = null;               // 2.0.1.0 (2018-8-11)

                    $scope.onBillingCompleted(tps);             // 2.0.2.0 (2018-11-15)
                }

            } else {

                // Broadcast progress to other controller
                if (tps.updateEvent) {
                    var e = {
                        connectionid: connectionid,
                        taskid: taskid,
                        tps: tps
                    };
                    $rootScope.$broadcast(tps.updateEvent, e);
                }
            }

        };

        $.connection.hub.error(function (error) {
            // 2.2.2.0 (2022-1-21)   Remove this due (CWE ID 117)
            //if ($scope.hub_logging) {
            //    console.log('*****SignalR error: ' + error)      
            //}
        });

        $.connection.hub.reconnecting(function () {
            if ($scope.hub_logging) {
                console.log("*****hub.reconnecting");
            }
        });

        $.connection.hub.reconnected(function () {
            if ($scope.hub_logging) {
                console.log("*****hub.reconnected");
            }
        });

        // 2.0.1.0 (2018-8-22)   If lost connection during running task, make reconnect
        $.connection.hub.disconnected(function () {

            // Logging
            if ($scope.hub_logging) {
                console.log("*****hub.disconnected");
                if ($.connection.hub.lastError) {
                    console.log("*****reason: " + $.connection.hub.lastError.message);
                }
            }

            // If lost connection during running task, make reconnect
            if ($scope.isRunningTask) {
                setTimeout(function () {
                    if ($scope.hub_logging) {
                        console.log("*****hub.start (Restart)");
                    }
                    $.connection.hub.start();
                }, 1000); // Restart connection after 1 seconds.
            }

        });

        // ------------------------------------------------------------------------------------------------------
        $scope.getPolicy = function () {
            $http({
                method: 'POST',
                url: 'PolicyBilling/GetPolicy',
                headers: $scope.tokenHeader,
                data: { policyId: $scope.SubSelected.PolicyId }           // 
            }).then(function (response) {
                var result = { isOK: true, selected: response.data };
                $scope.callback_Action(result);
            }, function (response) {

            });
        };

        // ------------------------------------------------------------------------------------------------------
        // 2.0.2.0 (2018-11-15)
        // 2.0.6.0 (2019-5-9)       Handle error message      
        $scope.onBillingCompleted = function (tps) {
            if (tps.isOK) {
                $scope.getPolicy();     // Policy data refresh later
            } else {
                // Prompt Error Message Box
                var data = {
                    convert: true,
                    icon: tps.icon,
                    title: tps.title,
                    content: tps.content,
                    button1: tps.button1
                };
                _service.promptMessageBox(data);
            }
        };

      

    }]);



