app.controller('appCtrlAllTransaction_SLM', ['$filter', '$controller', '$rootScope', '$scope', '$http', '$compile', '_service', '_enum',
    function($filter, $controller, $rootScope, $scope, $http, $compile, _service, _enum) {
        $controller('appCtrlAllTransaction', { $scope: $scope });

          
        // -------------------------------------------------------------------------------------------------------
        // SLM Customization
        // 1.0.4.38 (2016-1-6)  Soft Reminder for Update DR transaction
        $scope.reminderDebit = true;
        $scope.onPaymentStatusChanged = function () {
            if ($scope.isDebitType($scope.Selected.BillingType) && $scope.reminderDebit) {
               
                $scope.reminderDebit = false;

                $scope.$emit("messageBox:show",
                   {
                       clickAction1: null,
                       clickOption1: null,
                       clickAction2: $scope.eventCancel,
                       clickOption2: null,
                       convert: true,
                       icon: 'warning',
                       title: 'msg_title_Update_Reconciliation',
                       content: 'msg_msg_Reconciliation_Update_DR_Reminder',
                       button1: 'btn_Yes',
                       button2: 'btn_No',
                       style_btn1: '',
                       style_btn2: ''
                   });
            }
        };

        $scope.isDebitType = function (v) {
            var ret = false;
            if (v && $scope.lov_billingtype) {
                var lst = $filter('filter')($scope.lov_billingtype, function (x) {         // case insensitive
                    var ret = false;
                    if (x && v ) {
                        ret = (x.value.toLowerCase() == v.toLowerCase()) &&
                              (x.key.indexOf("IDX_INVOICETYPE_DEBIT") > -1);
                    }
                    return ret;
                });
                if (lst.length > 0) {
                    ret = true;
                }
            }
            return ret;
        }

        $scope.isOFS = function (v) {
            var ret = false;
            if (v && $scope.lov_processingmethod) {
                var lst = $filter('filter')($scope.lov_processingmethod, function (x) {         // case insensitive
                    var ret = false;
                    if (x && v) {
                        ret = (x.value.toLowerCase() == v.toLowerCase()) &&
                              (x.key === "IDX_PROCESSINGMETHOD_OFS");
                    }
                    return ret;
                });
                if (lst.length > 0) {
                    ret = true;
                }
            }
            return ret;
        };

        // ------------------------------------------------------------------------------------------------------
        // Init Stage Additional Customize Action
        $scope.initStageCustomize = function () {
            $scope.reminderDebit = true;
        };

    }]);
