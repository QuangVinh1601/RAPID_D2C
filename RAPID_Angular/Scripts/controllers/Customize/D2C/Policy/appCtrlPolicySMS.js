app.controller('appCtrlPolicySMS', ['$controller', '$scope', '$rootScope', '$http', '$compile', '_enum', '_service',
    function ($controller, $scope, $rootScope, $http, $compile, _enum, _service) {
        $controller('baseCtrlSubEditForm', { $scope: $scope });

        // -------------------------------------------------------------------------------------------
        $scope.sms = {};
        $scope.sel_sms = null;
        $scope.sel_corr_type = null;    // 2.0.10.0 (2019-12-2)

        $scope.perm = $scope.partial_sms.perm;      // Permission

        // -------------------------------------------------------------------------------------------------------
        // Get Data Event
        $scope.eventGetData = "policysms:getdata";
        $scope.urlGetData = "PolicySMS/GetData";
        $scope.cvItemName = "sms";          // Refer to CollectionView key


        $scope.master_index_key = "PolicyId";


        $scope.loadingStatus = null;


        // -------------------------------------------------------------------------------------------------------
        // Get Data 
        $scope.getData = function (params, option) {

            // Clear existing data firstly
            $scope.sms = {};
            $scope.sel_sms = null;
            $scope.sel_corr_type = null;    // 2.0.10.0 (2019-12-2)

            $http({
                url: $scope.urlGetData,
                method: "POST",
                params: params,
                headers: $scope.tokenHeader
            })
           .then(function (response) {
               var data = _service.parseDateFormat(response.data);
               if (data.sms) {
                   $scope.sms = data.sms;
               }
             
           })
            .finally(function () {
            });
        };

        // -------------------------------------------------------------------------------------------------------
        // Value Changed
        $scope.onValueChanged = function (newVal, oldVal) {
           // Do Nothing
        };

        // --------------------------------------------------------------------------------------------------------
        // Send SMS
        $scope.eventSendSMS = "policysms:sendsms";
        $scope.onSendSMS = function () {
            var content = 'msg_msg_SendSMS_Confirm' + '|' + $scope.sel_sms.value;
            $scope.$emit("messageBox:show",
               {
                   clickAction1: $scope.eventSendSMS,
                   clickOption1: null,
                   convert: true,
                   icon: 'warning',
                   title: 'msg_title_SendSMS',
                   content: content,
                   button1: 'btn_Yes',
                   button2: 'btn_No',
                   style_btn1: '',
                   style_btn2: ''
               });
        };

        $scope.$on($scope.eventSendSMS, function (s, e) {
            $('html, body').css("cursor", "wait");  // 1.9.7.0 (2018-7-27)
            $scope.loadingStatus = _service.stringFormat(_service.loadResourceString("str_SendSMS_InProgress"), $scope.sel_sms.value);
            var data = {
                PolicyId: $scope.Selected.PolicyId,
                SMSType: $scope.sel_sms.value
            };
            $http({
                method: 'POST',
                url: "PolicySMS/SendSMS",
                headers: $scope.tokenHeader,
                data: data
            }).then(function (response) {
                _service.promptMessageBox(response.data);
                $scope.sel_sms = null;
                $scope.loadingStatus = null;
                $('html, body').css("cursor", "auto");  // 1.9.7.0 (2018-7-27)
            }, function (response) {
                $scope.sel_sms = null;
                $scope.loadingStatus = null;
                $('html, body').css("cursor", "auto");  // 1.9.7.0 (2018-7-27)
            });
        });


        // ----------------------------------------------------------------------------------------------------------
        // Send Email

        $scope.isCorrTypeSelected = function () {
            var ret = false;
            if ($scope.sel_corr_type) {
                if ($scope.sel_corr_type.value) {
                    ret = !_service.isNullOrWhitespace($scope.sel_corr_type.value);
                }
            }
            return ret;
        };

        $scope.eventGenerate = "policysms:generate";
        $scope.onGenerate = function () {
            if ($scope.isCorrTypeSelected()) {
                var content = 'msg_msg_Confirm_Regen_eCorr' + '|' + $scope.sel_corr_type.value;
                $scope.$emit("messageBox:show",
                    {
                        clickAction1: $scope.eventGenerate,
                        clickOption1: null,
                        convert: true,
                        icon: 'warning',
                        title: 'msg_title_Correspondence',
                        content: content,
                        button1: 'btn_Yes',
                        button2: 'btn_No',
                        style_btn1: '',
                        style_btn2: ''
                    });
            }
        };

        $scope.$on($scope.eventGenerate, function (s, e) {

            $('html, body').css("cursor", "wait");  // 1.9.7.0 (2018-7-27)
            $scope.loadingStatus = _service.stringFormat(_service.loadResourceString("str_Regen_eCorr_InProgress"), $scope.sel_corr_type.value);
            $scope.parent.$parent.lockScreen = true;                      // Lock

            var data = {
                policy_id: $scope.Selected.PolicyId,
                corr_type_id: $scope.sel_corr_type.id,
                corr_type_value: $scope.sel_corr_type.value
            };
            $http({
                method: 'POST',
                url: "PolicySMS/GenerateCorrespondence",
                headers: $scope.tokenHeader,
                data: data
            }).then(function (response) {
                var data = response.data;
                if (data) {
                    if (!data.isOK) {
                        if (data.selected)
                            _service.updateMasterSelected($scope, $scope.parent, _service.decryptRecordFields(data.selected));  // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection

                        _service.promptMessageBox(data);
                        $scope.sel_corr_type = null;    // 2.0.10.0 (2019-12-2)
                        $scope.loadingStatus = null;
                        $scope.parent.$parent.lockScreen = false;                      // Unlock
                    } else {
                        // Return Task Guid
                        //if (data.guid) {
                        //    $scope.isRunning = true;
                        //    $scope.taskMonitor(data.guid);
                        //}
                        // 2.1.4.0 (2021-7-14)
                        if (data.jwt) {
                            $scope.taskMonitor(null, data.jwt);
                            $scope.isRunning = true;
                        }
                    }
                }
                $('html, body').css("cursor", "auto");  // 1.9.7.0 (2018-7-27)
            }, function (response) {
                $scope.parent.$parent.lockScreen = false;                      // Unlock
                $scope.sel_corr_type = null;    // 2.0.10.0 (2019-12-2)
                $scope.loadingStatus = null;
                $('html, body').css("cursor", "auto");  // 1.9.7.0 (2018-7-27)
            });
        });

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
        $rootScope.$on("policy_sms:hub_update_event", function (s, e) {

            var tps = e.tps;
            if (tps) {
                // Update last access time for SignalR
                $scope.updateTimeSignalR();

                // Update Progress 
                $scope.$apply();

                if (tps.isCompleted == true) {
                    $scope.update_isRunningTask(false);          // 2.0.1.0 (2018-8-21)
                    $.connection.hub.stop();


                    // Refresh Policy Record
                    var data = {
                        policyId: $scope.Selected.PolicyId
                    };
                    $http({
                        method: 'POST',
                        url: "PolicySMS/GetPolicy",
                        headers: $scope.tokenHeader,
                        data: data
                    }).then(function (response) {
                        var data = response.data;
                        if (data) {
                            _service.updateMasterSelected($scope, $scope.parent, _service.decryptRecordFields(data.selected));  // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection

                        }
                        $scope.isRunning = false;
                        $scope.parent.$parent.lockScreen = false;                      // Unlock
                        $scope.sel_corr_type = null;    // 2.0.10.0 (2019-12-2)
                        $scope.loadingStatus = null;
                        _service.promptMessageBox(tps);
                    }, function (response) {
                        $scope.isRunning = false;
                        $scope.parent.$parent.lockScreen = false;                      // Unlock
                        $scope.sel_corr_type = null;    // 2.0.10.0 (2019-12-2)
                        $scope.loadingStatus = null;
                        _service.promptMessageBox(tps);
                    });

                }
            }

        });

        // --------------------------------------------------------------------------------------------------------
        // Init Event Listener
        $scope.initEvtListener();


    }]);

