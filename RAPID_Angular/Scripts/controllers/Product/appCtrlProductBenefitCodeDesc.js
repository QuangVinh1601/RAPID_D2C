'use strict';


app.controller('appCtrlProductBenefitCodeDesc', ['$controller', '$scope', '$rootScope', '$http', '$compile', '_enum', '_service',
    function ($controller, $scope, $rootScope, $http, $compile, _enum, _service) {

    $controller('baseCtrlSubDataGrid', { $scope: $scope });


        $scope.cvBenefitCode = [];

        $scope.dgSetup = {
            height: "128px",
            selMode: "Row"
        };

        $scope.operMode = _enum.CRUD.Read;

        $scope.mvcController = "ProductBenefitCodeDesc";
        $scope.dgCtrlName = "dgBenefitCode";                   //  Refer to ctrlName of gridWrapper 
        $scope.editFormName = "edit_benefitcode";              //  Refer to Edit Form Name

        $scope.parent = $scope.$parent.$parent.$parent;         // navCtrl

        $scope.master_index_key = "BenefitLevelId";
        $scope.index_key = "BenefitCodeId";

        // -------------------------------------------------------------------------------------------------------
        $scope.SubSelected = {};            // Seleted Item from Sub datagrid

        // Context Menu
        $scope.cxtMnu = $scope.partial_bencode.cxtMnu;       //  Context Menu

        // ----------------------------------------------------------------------------------------------------------------------
        // Get Data
        $scope.eventGetData = "productbenefitcodedesc:getdata";
        $scope.urlGetData = "ProductBenefitCodeDesc/GetData";
        $scope.cvItemsName = "cvBenefitCode";

        // Add New 
        $scope.eventRequestAddNew = "productbenefitcodedesc:request_addnew";
        $scope.titleAddNew = "msg_title_Insert_BenefitCodeDesc";
        $scope.msgAddNew = "msg_msg_Request_InsertRecord";
        $scope.urlValidateAddNew = "ProductBenefitCodeDesc/ValidateAddNew";
        $scope.urlAddNew = "ProductBenefitCodeDesc/AddNew";


        // Update
        $scope.urlValidateUpdate = "ProductBenefitCodeDesc/ValidateUpdate";
        $scope.urlUpdate = "ProductBenefitCodeDesc/Update";

        // Delete 
        $scope.eventRequestDelete = "productbenefitcodedesc:request_delete";
        $scope.titleDelete = "msg_title_Delete_BenefitCodeDesc";
        $scope.msgDelete = "msg_msg_Request_DeleteRecord";

        $scope.urlDelete = "ProductBenefitCodeDesc/Delete";



        // ----------------------------------------------------------------------------------------------------------------------
        // Clean Data
        $scope.$on("productbenefitcodedesc:cleandata", function (s, e) {
            $scope.getData_Clean();
        });


        // ----------------------------------------------------------------------------------------------------------------------
        // Accordion Collapse Shown (get Data)
        $scope.onShownCollapse = function () {
            if ($scope.selBenefitLevel) {      // $scope.selBenefitLevel is from appCtrlProductBenefitLevel
                var params = { benefitLevelId: $scope.selBenefitLevel.BenefitLevelId };
                $scope.getData(params);
            }
        };

        // ----------------------------------------------------------------------------------------------------------------------
        // Init Event Listener
        $scope.initEvtListener();


        // ----------------------------------------------------------------------------------------------------------
        // Add New
        $scope.doRequestAddNew = function (e) {
            // Load New Record with default value
             if ($scope.selBenefitLevel) {      // $scope.selBenefitLevel is from appCtrlProductBenefitLevel
                var params = { benefitLevelId: $scope.selBenefitLevel.BenefitLevelId };
                _service.ajax('GET', $scope.url.appPath, $scope.mvcController, "NewRecord", $scope.tokenHeader, params).then(function (data) {
                    if (data) {
                        $scope.operMode = _enum.CRUD.Create;
                        var rec = _service.parseDateFormat(_service.decryptRecordFields(data));    // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection
                        $scope.SubSelected = rec;
                        _service.showPopup($scope[$scope.editFormName]);

                    }
                });
            }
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
                data: data 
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

        // -----------------------------------------------------------------------------------------------------------------------
        // Data Grid Height Resize
        $scope.height_BL = 225.0;
        $scope.$on("product:selectionchanged", function (s, e) {
            $scope.resizeDataGridHeight();
        });

        $scope.$on("benefit_spitter:resize", function (s, e) {
            $scope.height_BL = e;       // newHeight is passed by e.
            $scope.resizeDataGridHeight();
        });

        $scope.resizeDataGridHeight = function () {
            // Adjust Datagrid Height
            $scope.dgSetup.height = 353.0 - $scope.height_BL;
            $scope.dgSetup.height += ($scope.Selected.Takaful) ? 0.0 : 25.0;

            // 1.9.3.0 (2018-5-24)  Bugfix
            // Refresh Datagrid
            if ($scope.cvBenefitCode) {
                if (typeof $scope.cvBenefitCode.refresh !== "undefined")
                    $scope.cvBenefitCode.refresh();
            }
        };

}]);
