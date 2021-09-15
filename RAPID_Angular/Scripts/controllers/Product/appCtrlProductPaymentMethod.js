'use strict';




app.controller('appCtrlProductPaymentMethod', ['$controller', '$scope', '$rootScope', '$http', '$compile', '_enum', '_service',
    function ($controller, $scope, $rootScope, $http, $compile, _enum, _service) {
        $controller('baseCtrlSubDataGrid', { $scope: $scope });

        // 1.9.4.0 (2018-5-31)  Bug fix : collectionView use "items" instead of "sourceCollection"

        $scope.cvPaymentMethod = [];

        $scope.dgSetup = {
            height: "150px",
            selMode: "Row"
        };
    
        $scope.operMode = _enum.CRUD.Read;

        $scope.mvcController = "ProductPaymentMethod";
        $scope.dgCtrlName = "dgPaymentMethod";              //  Refer to ctrlName of gridWrapper 
        $scope.editFormName = "edit_paymentmethod";              //  Refer to Edit Form Name

        $scope.parent = $scope.$parent.$parent.$parent;  // navCtrl

        $scope.master_index_key = "ProductId";
        $scope.index_key = "PaymentMethodId";

        // -------------------------------------------------------------------------------------------------------
        $scope.SubSelected = {};            // Seleted Item from Sub datagrid

        // Context Menu
        $scope.cxtMnu = $scope.partial_payment.cxtMnu;       //  Context Menu

        // ----------------------------------------------------------------------------------------------------------------------
        // Get Data
        $scope.eventGetData = "productpaymentmethod:getdata";
        $scope.urlGetData = "ProductPaymentMethod/GetData";
        $scope.cvItemsName = "cvPaymentMethod";

        // Add New 
        $scope.eventRequestAddNew = "productpaymentmethod:request_addnew";
        $scope.titleAddNew = "msg_title_Insert_PaymentMethod";
        $scope.msgAddNew = "msg_msg_Request_InsertRecord";
        $scope.urlValidateAddNew = "ProductPaymentMethod/ValidateAddNew";
        $scope.urlAddNew = "ProductPaymentMethod/AddNew";


        // Update
        $scope.urlValidateUpdate = "ProductPaymentMethod/ValidateUpdate";
        $scope.urlUpdate = "ProductPaymentMethod/Update";

        // Delete 
        $scope.eventRequestDelete = "productpaymentmethod:request_delete";
        $scope.titleDelete = "msg_title_Delete_PaymentMethod";
        $scope.msgDelete = "msg_msg_Request_DeleteRecord";

        $scope.urlDelete = "ProductPaymentMethod/Delete";

        // ----------------------------------------------------------------------------------------------------------------------
        // Clean Data before getData
        $scope.getData_Clean = function () {
            $scope[$scope.cvItemsName] = [];
            $scope.selAccountDesc = null;
            $scope.$broadcast("producttransactioncharges:cleandata", null);
        };

        // ----------------------------------------------------------------------------------------------------------------------
        // Init Event Listener
        $scope.initEvtListener();

        // ----------------------------------------------------------------------------------------------------------
        // Add New
        $scope.confirmAddNew = function () {
            Validate($scope.urlValidateAddNew, $scope.urlAddNew);
        }


        // ----------------------------------------------------------------------------------------------------------
        // Update
        $scope.confirmUpdate = function () {
            Validate($scope.urlValidateUpdate, $scope.urlUpdate);
        }

        // --------------------------------------------------------------------------------------------------
        // Delete
        $scope.requestDelete = function (e) {
            if (e > -1) {
                $scope.operMode = _enum.CRUD.Delete;
                var cv = $scope[$scope.cvItemsName];
                $scope.SubSelected = cv.items[e];                 // Push Selected Item onto EditForm
                Save($scope.urlDelete);
            }
        };


        // ---------------------------------------------------------------------------------------------------------
        // Common Private fuction

        // Validate
        function Validate(urlValidate, urlSave) {

            $('html, body').css("cursor", "wait");      // 1.9.7.0 (2018-7-27)

            var data = {
                rec1: _service.encryptRecordFields($scope.SubSelected),     // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection
                rec2: null
            };

            $http({
                method: 'POST',
                url: urlValidate,
                headers: $scope.tokenHeader,
                data: data          // 
            }).then(function (response) {
                $('html, body').css("cursor", "auto");  // 1.9.7.0 (2018-7-27)
                var data = response.data;
                if (!data.isOK) {
                    _service.promptMessageBox(data);
                } else {
                    Save(urlSave);
                }
            }, function (response) {
                $('html, body').css("cursor", "auto");  // 1.9.7.0 (2018-7-27)
            });
        }

        // Save
        function Save(urlSave) {

            $('html, body').css("cursor", "wait");      // 1.9.7.0 (2018-7-27)

            var data = {
                rec1: _service.encryptRecordFields($scope.SubSelected),     // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection
                rec2: null
            };

            $http({
                method: 'POST',
                url: urlSave,
                headers: $scope.tokenHeader,
                data: data
            }).then(function (response) {
                $('html, body').css("cursor", "auto");  // 1.9.7.0 (2018-7-27)
                $scope.callback_Action(response.data);      // Generic CallBack Handle
            }, function (response) {
                $('html, body').css("cursor", "auto");  // 1.9.7.0 (2018-7-27)
            });
        }




        // ----------------------------------------------------------------------------------------------------------------------
        // DataGrid Selection Changed
        $scope.selPaymentMethod = null;
        $scope.selAccountDesc = null;
        $scope.dgSelectionChanged = function (s, e) {
            if (e) {
                var row = e._rng._row;
                if (row > -1) {
                    $scope.selPaymentMethod = $scope.cvPaymentMethod.items[row];
                    if ($scope.selPaymentMethod) {
                        $scope.selAccountDesc = " (" + $scope.selPaymentMethod.AccountDescription + ")";
                        var params = { paymentMethodId: $scope.selPaymentMethod.PaymentMethodId };
                        $scope.$broadcast("producttransactioncharges:getdata", params);
                    } else {
                        $scope.selAccountDesc = null;
                    }

                }
            }
        }

}]);
