app.controller('baseCtrlClaimInsert_D2C', ['$filter', '$controller', '$rootScope', '$scope', '$http', '$compile', '_service', '_enum',
    function ($filter, $controller, $rootScope, $scope, $http, $compile, _service, _enum) {
        $controller('baseCtrlClaimInsert', { $scope: $scope });


        // 2.0.5.0 (2019-3-11)  
        $scope.onDblClickPolicyList = function () {

            var content = ($scope.client === "BSOMPO") ? "msg_msg_Confirm_Claim_PolicySearch_BSOMPO" :   "msg_msg_Confirm_Claim_PolicySearch";
            content = content + "|" + $scope.policySearch.Selected.PolicyNumber;

            $scope.$emit("messageBox:show",
            {
                clickAction1: "claiminsert:policy_selected",
                clickOption1: $scope.policySearch.Selected,
                convert: true,
                icon: 'warning',
                title: 'msg_title_Insert_Claim',
                content: content,
                button1: 'btn_Yes',
                button2: 'btn_No',
                style_btn1: '',
                style_btn2: ''
            });

        }


    }]);