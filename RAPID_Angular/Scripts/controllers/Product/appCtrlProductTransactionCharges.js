'use strict';


app.controller('appCtrlProductTransactionCharges', ['$filter', '$controller', '$scope', '$rootScope', '$http', '$compile', '_enum', '_service',
    function ($filter, $controller, $scope, $rootScope, $http, $compile, _enum, _service) {
        $controller('baseCtrlSubDataGrid', { $scope: $scope });

        $scope.cvTransactionCharges = [];

        $scope.dgSetup = {
            height: "150px",
            selMode: "Row"
        };

    
        $scope.operMode = _enum.CRUD.Read;

        $scope.mvcController = "ProductTransactionCharges";
        $scope.dgCtrlName = "dgTransactionCharges";                     //  Refer to ctrlName of gridWrapper 
        $scope.editFormName = "edit_transactioncharges";                //  Refer to Edit Form Name


        $scope.parent = $scope.$parent.$parent.$parent;                 // navCtrl


        
        // -------------------------------------------------------------------------------------------------------
        $scope.SubSelected = {};            // Seleted Item from Sub datagrid


        // Context Menu
        $scope.cxtMnu = $scope.partial_transaction.cxtMnu;       //  Context Menu



        $scope.master_index_key = "PaymentMethodId";
        $scope.index_key = "TransactionChargeId";

        // ----------------------------------------------------------------------------------------------------------------------
        // Get Data
        $scope.eventGetData = "producttransactioncharges:getdata";
        $scope.urlGetData = "ProductTransactionCharges/GetData";
        $scope.cvItemsName = "cvTransactionCharges";

        // Add New 
        $scope.eventRequestAddNew = "producttransactioncharges:request_addnew";
        $scope.titleAddNew = "msg_title_Insert_TransactionCharge";
        $scope.msgAddNew = "msg_msg_Request_InsertRecord";
        $scope.urlValidateAddNew = "ProductTransactionCharges/ValidateAddNew";
        $scope.urlAddNew = "ProductTransactionCharges/AddNew";


        // Update
        $scope.urlValidateUpdate = "ProductTransactionCharges/ValidateUpdate";
        $scope.urlUpdate = "ProductTransactionCharges/Update";

        // Delete 
        $scope.eventRequestDelete = "producttransactioncharges:request_delete";
        $scope.titleDelete = "msg_title_Delete_TransactionCharge";
        $scope.msgDelete = "msg_msg_Request_DeleteRecord";

        $scope.urlDelete = "ProductTransactionCharges/Delete";

        // ----------------------------------------------------------------------------------------------------------------------
        // Clean Data
        $scope.$on("producttransactioncharges:cleandata", function (s, e) {
            $scope.getData_Clean();
        });


        // ----------------------------------------------------------------------------------------------------------------------
        // Add New
        $scope.doRequestAddNew = function (e) {
            // Load New Record with default value
            var params = { paymentMethodId: $scope.selPaymentMethod.PaymentMethodId };
            _service.ajax('GET', $scope.url.appPath, $scope.mvcController, "NewRecord", $scope.tokenHeader, params).then(function (data) {
                if (data) {
                    $scope.operMode = _enum.CRUD.Create;
                    var rec = _service.parseDateFormat(_service.decryptRecordFields(data));    // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection
                    $scope.SubSelected = rec;
                    _service.showPopup($scope[$scope.editFormName]);

                }
            });
        };
      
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
                data: data           // 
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
        // Init Event Listener
        $scope.initEvtListener();

        // ----------------------------------------------------------------------------------------------------------------------
        // Check Charge Fee Type whenever is "Transation Fee"
        // filter by LookupKey contains TRANSACTIONFEE
        $scope.isTransactionFee = function () {
            var ret = false;
            if ($scope.SubSelected && $scope.lov_chargetype) {
                var v = $scope.SubSelected.ChargeType;
                var lst = $filter('filter')($scope.lov_chargetype, { key: 'TRANSACTIONFEE', value: v }, false);     
                if (lst.length > 0) {
                    ret = true;
                }
            }
            return ret;
        };


}]);
