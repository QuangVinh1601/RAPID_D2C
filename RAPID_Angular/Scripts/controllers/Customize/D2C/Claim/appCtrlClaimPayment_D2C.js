// For D2C Version, not devired from appCtrlClaimPayment
app.controller('appCtrlClaimPayment_D2C', ['$timeout', '$filter', '$controller', '$scope', '$rootScope', '$http', '$compile', '_enum', '_service',
    function ($timeout, $filter, $controller, $scope, $rootScope, $http, $compile, _enum, _service) {
        $controller('baseCtrlSubEditForm', { $scope: $scope });

        // -------------------------------------------------------------------------------------------
        $scope.ClaimPayment = {};

        // -------------------------------------------------------------------------------------------------------
        // Get Data 
        $scope.eventGetData = "claimpayment:getdata";
        $scope.urlGetData = "ClaimPayment/GetData";
        $scope.cvItemName = "ClaimPayment";          // Refer to CollectionView key

        $scope.perm = $scope.partial_pay.perm;      // Permission

        $scope.master_index_key = "ClaimId";
        $scope.index_key = "ClaimPaymentId";


        // -----------------------------------------------------------------------------------------------------
        // Service Request

        // Update
        $scope.urlUpdate = "ClaimPayment/Update";

        // Cancel
        $scope.eventCancel = "claimpayment:cancel";


        // -----------------------------------------------------------------------------------------------------
        // isReadOnly
        $scope.isReadOnly = function () {
            var ret = false;
            if ($scope.ClaimPayment) {
                if ($scope.ClaimPayment.AssessmentStatus_lk === "IDX_CLAIMPAYMENTSTATUS_PAID" ||
                    $scope.ClaimPayment.AssessmentStatus_lk == "IDX_CLAIMPAYMENTSTATUS_SUBMITTED") {
                    ret = true;
                }
            }
            return ret;
        };


        // --------------------------------------------------------------------------------------------------------
        // CONFIRM

        $scope.onClickConfirm = function () {

            $('html, body').css("cursor", "wait");      // 1.9.7.0 (2018-7-27)

            var data = {
                rec1: _service.encryptRecordFields($scope[$scope.cvItemName]),  // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection
                rec2: null
            };

            // Save Data
            $http({
                method: 'POST',
                url: $scope.urlUpdate,
                headers: $scope.tokenHeader,
                data: data
            }).then(function (response) {
                $('html, body').css("cursor", "auto");  // 1.9.7.0 (2018-7-27)
                $scope.callback_Action(response.data);
            }, function (response) {
                $('html, body').css("cursor", "auto");  // 1.9.7.0 (2018-7-27)
            });
        };

        // ------------------------------------------------------------------------------------------------------
        // CallBack Action
        $scope.callback_Action = function (data) {
            if (!data.isOK) {
                if (data.isDetectChanged) {
                    //if (data.selected)
                    //    _service.updateMasterSelected($scope, $scope.parent, data.selected);
                    if (data.rec) {
                        var rec = _service.parseDateFormat(_service.decryptRecordFields(data.rec));     // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection
                        $scope.ClaimPayment = rec;
                        $scope.editItem.oldVal = rec;
                        $scope.isEnabled = {
                            confirm: false,
                            cancel: true
                        };
                    }
                }
                _service.promptMessageBox(data);
            } else {
                var params = {};
                params[$scope.master_index_key] = $scope.Selected[$scope.master_index_key];
                $scope.getData(params);

                if (data.selected)
                    _service.updateMasterSelected($scope, $scope.parent, _service.decryptRecordFields(data.selected));  // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection

                _service.initStage($scope, $scope.parent);

                $scope.operMode = _enum.CRUD.Read;
            }
        };

        // -------------------------------------------------------------------------------------------------------
        $scope.getData = function (params, option) {

           // console.log(params);

            // Clear existing data firstly
            $scope[$scope.cvItemName] = [];

            $http({
                url: $scope.urlGetData,
                method: "POST",
                data: params,
                headers: $scope.tokenHeader
            })
                .then(function (response) {
                    // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection
                    var data = _service.parseDateFormat(response.data);
                    if (data.length > 0) {
                        $scope[$scope.cvItemName] = _service.decryptRecordFields(data[0]);        // Only single record for DataSegmentation
                    } else {
                        $scope[$scope.cvItemName] = [];              // ??
                    }
                })
                .finally(function () {
                });
        };


        // ----------------------------------------------------------------------------------------------
        // Init Event Listener
        $scope.initEvtListener();

    }]);