'use strict';


app.controller('appCtrlProductReinsurance', ['$controller', '$scope', '$rootScope', '$http', '$compile', '_enum', '_service',
    function ($controller, $scope, $rootScope, $http, $compile, _enum, _service) {
        $controller('baseCtrlSubDataGrid', { $scope: $scope });


        $scope.cvReinsurance = [];

        $scope.dgSetup = {
            height: "300px",
            selMode: "Row"
        };

        $scope.dgCtrlName = "dgReinsurance";              //  Refer to ctrlName of gridWrapper 
        $scope.editFormName = "edit_reinsurance";         //  Refer to Edit Form Name


        $scope.parent = $scope.$parent.$parent.$parent;  // navCtrl

        $scope.operMode = _enum.CRUD.Read;

        //$scope.mvcController = "PolicyServiceRequests";
        $scope.master_index_key = "ProductId";
        //$scope.index_key = "ServiceRequestId";

        // -------------------------------------------------------------------------------------------------------
        $scope.SubSelected = {};            // Seleted Item from Sub datagrid


        // Context Menu
        $scope.cxtMnu = $scope.partial_reinsurance.cxtMnu;       //  Context Menu

        // -------------------------------------------------------------------------------------------------------
        // Cancel Button
        $scope.onClickCancel = function (s, e) {

            // Refresh Data
            var params = {};
            params[$scope.master_index_key] = $scope.SubSelected[$scope.master_index_key];
            $scope.getData(params);

            _service.hidePopup($scope[$scope.editFormName]);
            $scope.operMode = _enum.CRUD.Read;
        };



        // ----------------------------------------------------------------------------------------------------------------------
        // Get Data
        $scope.eventGetData = "productreinsurance:getdata";
        $scope.urlGetData = "ProductReinsurance/GetData";
        $scope.cvItemsName = "cvReinsurance";

        // Update
        $scope.urlValidateUpdate = "ProductReinsurance/ValidateUpdate";
        $scope.urlUpdate = "ProductReinsurance/Update";

        // --------------------------------------------------------------------------------------------------
        // UPDATE
        $scope.confirmUpdate = function () {

            $('html, body').css("cursor", "wait");      // 1.9.7.0 (2018-7-27)

            var data = {
                rec: _service.encryptRecordFields($scope.SubSelected)   // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection
            };

            $http({
                method: 'POST',
                url: $scope.urlValidateUpdate,
                headers: $scope.tokenHeader,
                data: data
            }).then(function (response) {
                $('html, body').css("cursor", "auto");  // 1.9.7.0 (2018-7-27)
                var data = response.data;
                if (!data.isOK) {
                    _service.promptMessageBox(data);
                } else {
                    Save();
                }
            }, function (response) {
                $('html, body').css("cursor", "auto");  // 1.9.7.0 (2018-7-27)
            });
        }

        function Save() {
            $('html, body').css("cursor", "wait");      // 1.9.7.0 (2018-7-27)

            var data = {
                rec1: _service.encryptRecordFieldsList($scope.cvReinsurance.items),
                rec2: $scope.Selected.ProductId
            };

            $http({
                method: 'POST',
                url: $scope.urlUpdate,
                headers: $scope.tokenHeader,
                data: data
            }).then(function (response) {
                $('html, body').css("cursor", "auto");  // 1.9.7.0 (2018-7-27)
                $scope.callback_Action(response.data);      // Generic CallBack Handle
            }, function (response) {
                $('html, body').css("cursor", "auto");  // 1.9.7.0 (2018-7-27)
            });
        };

        // ----------------------------------------------------------------------------------------------
        // Reinsurer Changed
        $scope.onReinsurerChanged = function () {
            if ($scope.SubSelected) {
                // Reset Record if Reinsurer is null
                var rec = $scope.SubSelected;
                if (_service.isNullOrWhitespace(rec.Reinsurer)) {
                    rec.ReinsuranceAdminFee = 0.0;
                    rec.ReinsuranceCommissionRate = 0.0;
                    rec.ReinsurancePercent = 0.0;
                    rec.ReinsuranceProductCode = null;
                }
            }
        };

        // ----------------------------------------------------------------------------------------------
        // Init Event Listener
        $scope.initEvtListener();

}]);
