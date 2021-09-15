'use strict';


app.controller('appCtrlProductCoverageOption', ['$filter','$controller', '$scope', '$rootScope', '$http', '$compile', '_enum', '_service',
    function ($filter, $controller, $scope, $rootScope, $http, $compile, _enum, _service) {
        $controller('baseCtrlSubDataGrid', { $scope: $scope });

        // 1.9.4.0 (2018-5-31)  Bug fix : collectionView use "items" instead of "sourceCollection"

        $scope.cvCoverage = [];

        $scope.dgSetup = {
            height: 128.0,
            selMode: "Row"
        };

        $scope.IE_Version = _service.detectIE();             // Check whenever the browser is IE/Edge

        $scope.operMode = _enum.CRUD.Read;

        $scope.mvcController = "ProductCoverageOption";
        $scope.dgCtrlName = "dgCoverage";                   //  Refer to ctrlName of gridWrapper 
        $scope.editFormName = "edit_coverage";              //  Refer to Edit Form Name

        $scope.parent = $scope.$parent.$parent.$parent;         // navCtrl

        $scope.master_index_key = "BenefitLevelId";
        $scope.index_key = "CoverageId";

        // -------------------------------------------------------------------------------------------------------
        $scope.SubSelected = {};            // Seleted Item from Sub datagrid

        // Context Menu
        $scope.cxtMnu = $scope.partial_coverage.cxtMnu;       //  Context Menu

        // ----------------------------------------------------------------------------------------------------------------------
        // Get Data
        $scope.eventGetData = "productcoverageoption:getdata";
        $scope.urlGetData = "ProductCoverageOption/GetData";
        $scope.cvItemsName = "cvCoverage";

        // Add New 
        $scope.eventRequestAddNew = "productcoverageoption:request_addnew";
        $scope.titleAddNew = "msg_title_Insert_CoverageOption";
        $scope.msgAddNew = "msg_msg_Request_InsertRecord";
        $scope.urlValidateAddNew = "ProductCoverageOption/ValidateAddNew";
        $scope.urlAddNew = "ProductCoverageOption/AddNew";

        // Update
        $scope.urlValidateUpdate = "ProductCoverageOption/ValidateUpdate";
        $scope.urlUpdate = "ProductCoverageOption/Update";

        // Delete 
        $scope.eventRequestDelete = "productcoverageoption:request_delete";
        $scope.titleDelete = "msg_title_Delete_CoverageOption";
        $scope.msgDelete = "msg_msg_Request_DeleteRecord";

        $scope.urlDelete = "ProductCoverageOption/Delete";

        // ----------------------------------------------------------------------------------------------------------------------
        // Clean Data
        $scope.$on("productcoverageoption:cleandata", function (s, e) {
            $scope.getData_Clean();
        });

        $scope.getData_Clean = function () {
            $scope[$scope.cvItemsName] = [];
            $scope.selCoverageOption = null;
            $scope.$broadcast("productindividualrate:cleandata", null);


        };

        // -------------------------------------------------------------------------------------------------------------------------
        // DataGrid Selection Changed  (Update Child DataGrids)
        $scope.selCoverageOption = null;
        $scope.dgSelectionChanged = function (s, e) {
            if (e) {
                var row = e._rng._row;
                if (row > -1) {
                    $scope.selCoverageOption = $scope.cvCoverage.items[row];
                    if ($scope.selCoverageOption) {
                        var params = { coverageOptionId: $scope.selCoverageOption.CoverageId };
                        $scope.$broadcast("productindividualrate:getdata", params);
                    } 
                }
            }
        }

        // -------------------------------------------------------------------------------------------------------------------------
        // Accordion Collapse Shown (get Data)
        $scope.onShownCollapse = function () {
            if ($scope.selBenefitLevel) {      // $scope.selBenefitLevel is from appCtrlProductBenefitLevel
                var params = { benefitLevelId: $scope.selBenefitLevel.BenefitLevelId };
                $scope.getData(params);
            }
        };

   

        // ----------------------------------------------------------------------------------------------------------------------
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

        // ----------------------------------------------------------------------------------------------------------------------
        // Update
        $scope.confirmUpdate = function () {
            Validate($scope.urlValidateUpdate, $scope.urlUpdate);
        }

        // ----------------------------------------------------------------------------------------------------------------------
        // Delete
        $scope.requestDelete = function (e) {
            if (e > -1) {
                $scope.operMode = _enum.CRUD.Delete;
                var cv = $scope[$scope.cvItemsName];
                $scope.SubSelected = cv.items[e];                 // Push Selected Item onto EditForm
                Save($scope.urlDelete);
            }
        };

        // ----------------------------------------------------------------------------------------------------------------------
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
                data: data         // 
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
        // Check whenever this is individual product
        $scope.isIndividualProduct = function () {
            var ret = true;
            if ($scope.Selected && $scope.lov_productratetype) {
                var lst = $filter('filter')($scope.lov_productratetype, { key: "IDX_PRODUCTRATETYPE_INDIVIDUAL", value: $scope.Selected.ProductRateType }, true);
                ret = (lst.length > 0) ? true : false;
            }
            return ret;
        };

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

            // Workaround set height of spitter for IE10/IE11
            $scope.resizeSplitterHeight();


            // 1.9.3.0 (2018-5-24)  Bugfix
            // Refresh Coverage Datagrid
            if ($scope.cvCoverage) {
                if (typeof $scope.cvCoverage.refresh !== "undefined")
                    $scope.cvCoverage.refresh();
            }
        };


        $scope.resizeSplitterHeight = function () {
            if ($scope.IE_Version == "10" || $scope.IE_Version == "11") {
                var heightSpitter = $scope.dgSetup.height + 72.0;
                $("#RateSpitter").height(heightSpitter);
            }
        };


        // -----------------------------------------------------------------------------------------------------------------------
        // Data Grid Width Resize
        $("#ProductRatePanelLeft").resizable({
            handleSelector: ".splitter",
            resizeHeight: false,
            onDrag: function (event, $el, newWidth, newHeight, opt) {

                // Let right panel at least have min width
                var w = window,
                   d = document,
                   e = d.documentElement,
                   g = d.getElementsByTagName('body')[0],
                   windowWidth = w.innerWidth || e.clientWidth || g.clientWidth,
                   windowHeight = w.innerHeight || e.clientHeight || g.clientHeight;

                var maxPanelLeftWidth = windowWidth - 350;  //???

                if (newWidth > maxPanelLeftWidth)
                    newWidth = maxPanelLeftWidth;

                $el.width(newWidth);

                // Refresh Coverage Datagrid
                if ($scope.cvCoverage) {
                    $scope.cvCoverage.refresh();
                }

                // Refrsh Individual Rate Datagrid
                $scope.$broadcast("rate_spitter:resize", newWidth);

                // explicitly return **false** if you don't want 
                // auto-height computation to occur
                return false;
            }
        });



        // -------------------------------------------------------------------------------------------------------------------------
        // Init Event Listener
        $scope.initEvtListener();


        // Workaround set height of spitter for IE10/IE11
        $scope.resizeSplitterHeight();          // Running at init

}]);

