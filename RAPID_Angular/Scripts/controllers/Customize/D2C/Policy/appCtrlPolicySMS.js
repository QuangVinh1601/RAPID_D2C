app.controller('appCtrlPolicySMS', ['$controller', '$scope', '$rootScope', '$http', '$compile', '_enum', '_service',
    function ($controller, $scope, $rootScope, $http, $compile, _enum, _service) {
        $controller('baseCtrlSubEditForm', { $scope: $scope });

        // -------------------------------------------------------------------------------------------
        $scope.sms = {};
        $scope.sel_sms = null;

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

            $http({
                url: $scope.urlGetData,
                method: "GET",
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

        // --------------------------------------------------------------------------------------------------------
        // Init Event Listener
        $scope.initEvtListener();


    }]);

