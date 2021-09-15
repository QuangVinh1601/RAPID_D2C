'use strict';

// add controller to app module
app.controller('appCtrlProduct', ['$interval', '$filter', '$controller', '$rootScope', '$scope', '$http', '$compile', '_service', '_enum',
    function ($interval, $filter, $controller, $rootScope, $scope, $http, $compile, _service, _enum) {
        $controller('baseCtrlMainDataGrid', { $scope: $scope });

        // 1.9.4.0 (2018-5-31)  Bug fix : collectionView use "items" instead of "sourceCollection"

        // ------------------------------------------------------------------------------------------------------
        // Grid Config
        $scope.dgSetup = {
            autoHeight: {
                isEnabled: true,
                minHeight: 225,             // 2.0.8.0 (2019-7-8)
                offHeightAdj: 35,
                offHeightAdjSM: 35,
                offsetElements: ['#navContainer', '#tabcontent']
            },
            selMode: "Row"
        };

        $scope.eventMainGridScrollIntoView = "datagrid:scrollintoview";

        $interval(function () {
            $scope.$broadcast("datagrid:resize", "product");                    // Resize flexgrid
            $scope.$broadcast($scope.eventMainGridScrollIntoView, "product");   // Main Datagrid Record Scroll into view  (1.9.3.0 (2018-5-16))
        }, 250);



        $scope.mvcController = "Product"
        $scope.master_index_key = "ProductId";

        // Cancel
        $scope.eventCancel = "product:cancel";
               
        // ------------------------------------------------------------------------------------------------------
        // Copy
        $scope.eventRequestCopy = "product:request_copy";
        $scope.titleCopy = "msg_title_Copy_Product";
        $scope.msgCopy = "msg_msg_Request_CopyRecord";

        $scope.urlValidateCopy = "Product/ValidateCopy";
        $scope.urlCopy = "Product/Copy";

        $scope.copy = {
            control: null,
            title: null,
            data: {
                scr_prod_code: null,
                dsc_prod_code: null
            }
        };

        // Add New 
        $scope.eventRequestAddNew = "product:request_add_new";
        $scope.titleAddNew = "msg_title_Insert_Product";
        $scope.msgAddNew = "msg_msg_Request_InsertRecord";

        $scope.eventAddNewDone = "product:add_new:done";
        $scope.urlValidateAddNew = "Product/ValidateAddNew";
        $scope.urlAddNew = "Product/AddNew";


        // Update
        $scope.eventUpdate = "product:update";
        $scope.urlValidateUpdate = "Product/ValidateUpdate";
        $scope.urlUpdate = "Product/Update";

         // Delete
        $scope.eventRequestDelete = "product:request_delete";
        $scope.titleDelete = "msg_title_Delete_Product";
        $scope.msgDelete = "msg_msg_Request_DeleteRecord";

        $scope.eventDelete = "product:delete";
        $scope.urlDelete = "Product/Delete";

        // -----------------------------------------------------------------------------------------------------------------
        // Run Init Event Listener
        $scope.initEvtListener();

        //--------------------------------------------------------------------------------------------------------
        // Context Menu
        $scope.onClickContextMenu = function (s, e) {
            var action = s.selectedItem.action;
            var row = s.selectedItem.row;
            switch (action) {
                case "addnew":
                    $scope.onClickAddNew();
                    break;
                case "copy":
                    $scope.onClickCopy(row);
                    break;
                case "delete":
                    $scope.onClickDelete(row);
                    break;
            }
        };

        //--------------------------------------------------------------------------------------------------------
        // Copy
        $scope.onClickCopy = function (row) {
            $scope.$emit("messageBox:show",
           {
               clickAction1: $scope.eventRequestCopy,
               clickOption1: row,
               convert: true,
               icon: 'warning',
               title: $scope.titleCopy,
               content: $scope.msgCopy,
               button1: 'btn_Yes',
               button2: 'btn_No',
               style_btn1: '',
               style_btn2: ''
           });
        };

        $scope.$on($scope.eventRequestCopy, function (s, e) {
            if (e > -1 && $scope.copy.control) {
                var prod = $scope.cvPaging.items[e];
                if (prod) {
                    $scope.operMode = _enum.CRUD.Create;
                    $scope.copy.data.dsc_prod_code = null;
                    $scope.copy.data.scr_prod_code = prod.ProductCode;
                    $scope.copy.title = _service.stringFormat(_service.loadResourceString("msg_title_ProductCopy_From"), prod.ProductCode);
                    _service.showPopup($scope.copy.control);
                }
            }

        });

        $scope.onClickCancel_Copy = function (s, e) {
            if ($scope.copy.control) {
                _service.hidePopup($scope.copy.control);
            }
            $scope.operMode = _enum.CRUD.Read;
        };

        $scope.onClickConfirm_Copy = function (s, e) {
            Validate($scope.urlValidateCopy, $scope.urlCopy, $scope.copy.data);
        };

        // ------------------------------------------------------------------------------------------------------
        // Add New
        $scope.confirmAddNew = function () {
            Validate($scope.urlValidateAddNew, $scope.urlAddNew, $scope.Selected);
        }

        $scope.callback_AddNew = function (data) {
            if (data.isOK) {
                data.clickAction1 = $scope.eventAddNewDone;
                data.clickOption1 = data.search;
            }
            _service.promptMessageBox(data);
        };

        $scope.addNewDone = function (e) {
            $scope.doSimpleSearch(e);       // Function from Parent Controller (navCtrl)
        };

        // -----------------------------------------------------------------------------------------------------
        // Update
        $scope.confirmUpdate = function () {
            Validate($scope.urlValidateUpdate, $scope.urlUpdate, $scope.Selected);
        }

        // ------------------------------------------------------------------------------------------------------
        // Delete
        $scope.requestDelete = function (e) {
            if (e > -1) {
                $('html, body').css("cursor", "wait");          // 1.9.7.0 (2018-7-27)
                $scope.operMode = _enum.CRUD.Delete;
                var rec = $scope.cvPaging.items[e];
                var data = {
                    rec1: _service.encryptRecordFields(rec),        // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection
                    rec2: null
                };
                $http({
                    method: 'POST',
                    url: $scope.urlDelete,
                    headers: $scope.tokenHeader,
                    data: data
                }).then(function (response) {
                    $('html, body').css("cursor", "auto");      // 1.9.7.0 (2018-7-27)
                    $scope.callback_Action(response.data);      // Generic CallBack Handle
                }, function (response) {
                    $('html, body').css("cursor", "auto");      // 1.9.7.0 (2018-7-27)
                });
            }
        };

        // -------------------------------------------------------------------------------------------------------
        // Common Private Function

        function Validate(urlValidate, urlSave, rec) {
            var data = {
                rec1: _service.encryptRecordFields(rec),        // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection
                rec2: null
            };

            $http({
                method: 'POST',
                url: urlValidate,
                headers: $scope.tokenHeader,
                data: data
            }).then(function (response) {
                Callback_Validate(response.data, urlSave, rec);
            }, function (response) {

            });

        };

        function Callback_Validate(data, urlSave, rec) {
            if (!data.isOK) {
                _service.promptMessageBox(data);
            } else {
                Save(urlSave, rec);
            }
        };

        function Save(urlSave, rec) {

            $('html, body').css("cursor", "wait");      // 1.9.7.0 (2018-7-27)

            var data = {
                rec1: _service.encryptRecordFields(rec),        // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection
                rec2: null
            };

            $http({
                method: 'POST',
                url: urlSave,
                headers: $scope.tokenHeader,
                data: data
            }).then(function (response) {

                $('html, body').css("cursor", "auto");  // 1.9.7.0 (2018-7-27)

                if (angular.equals($scope.operMode, _enum.CRUD.Create)) {
                    $scope.callback_AddNew(response.data);
                } else {
                    $scope.callback_Action(response.data);
                }
                
                // 1.9.3.0 (2018-5-23) Bugfix
                if ($scope.copy.control) {
                    _service.hidePopup($scope.copy.control);
                }
            }, function (response) {
                $('html, body').css("cursor", "auto");  // 1.9.7.0 (2018-7-27)
            });

        };

        // --------------------------------------------------------------------------------------------------------
        // ItemFormatter
        // Use "ItemFormatter"  better than by CellTemplate
        $scope.dgItemFormatter = function (panel, r, c, cell) {
            // ProductCode and PolicyNuber has hyperlink.
            if (panel.cellType == wijmo.grid.CellType.Cell) {
                var col = panel.columns[c];
                if (col._binding._path == 'ProductCode') {
                    var def = $scope.dgColumns.filter(function (x) { return x.binding == 'ProductCode' });
                    if (def[0]) {
                        if (def[0].href == true) {
                            cell.innerHTML = "<div><a ng-click='onProductCodeClick(\"" + cell.innerHTML + "\")'>" + cell.innerHTML + "</a></div>";
                            $compile(cell)($scope);   // link element to $scope and then ng-click will work.   
                        }
                    }
                }
            }
        }

        // 2.1.5.0 (2021-9-2)
        $scope.onProductCodeClick = function (prod_code) {
            var qs = "prod_code=" + prod_code;
            $scope.LocHrefWithToken(qs, "Policy");
        }
      
        // --------------------------------------------------------------------------------------------------------
        // Handle Benefit Accordion when selected Non-Takaful Product 
        // 1. Collapse Panel "takaful_panel" should be hidden (done at partial_benefit.cshtml already)
        // 2. If active Collapse Panel is "takaful_panel" then set other collapse panel "rate_panel" as Active.
        // 3. Notice all children about SelectedChanged
        $scope.dgSelectionChangedCustomize = function (s, e) {
            if ($scope.Selected) {
                if (!$scope.Selected.Takaful) {
                    var id = $('#accordion_benefit .in').parent().attr("id");   // Find Active Collapse Panel
                    if (id === "takaful_panel") {
                        $('#rate_link').click();                                // click "rate_link" to back "rate_panel"
                    }
                 
                }

                // Notice all children about SelectedChanged
                $scope.$broadcast("product:selectionchanged", null);
            }
        };

    }]);

