
'use strict';


app.controller('appCtrlProductBenefitLevel', ['$controller', '$scope', '$rootScope', '$http', '$compile', '_enum', '_service',
    function ($controller, $scope, $rootScope, $http, $compile, _enum, _service) {
        $controller('baseCtrlSubDataGrid', { $scope: $scope });

        // 1.9.4.0 (2018-5-31)  Bug fix : collectionView use "items" instead of "sourceCollection"

        $scope.cvBenefitLevel = [];

        $scope.dgSetup = {
            height: "140px",
            selMode: "Row"
        };

        //$scope.dgSetup = {
        //    height: "auto",
        //    maxHeight: "200px",
        //    selMode: "Row"
        //};


        //$scope.dgSetup = {
        //    autoHeight: {
        //        isEnabled: true,
        //        minHeight: 75,
        //        offHeightAdj: 0,
        //        offHeightAdjSM: 0
        //    },
        //    selMode: "Row"
        //};

        $scope.operMode = _enum.CRUD.Read;

        $scope.mvcController = "ProductBenefitLevel";
        $scope.master_index_key = "ProductId";
        $scope.index_key = "BenefitLevelId";

        $scope.dgCtrlName = "dgBenefitLevel";                   //  Refer to ctrlName of gridWrapper 
        $scope.editFormName = "edit_benefitlevel";              //  Refer to Edit Form Name

        $scope.parent = $scope.$parent.$parent.$parent;  // navCtrl

        // ----------------------------------------------------------------------------------------------------------------------
        $scope.SubSelected = {};            // Seleted Item from Sub datagrid

        // Context Menu
        $scope.cxtMnu = $scope.partial_ben.cxtMnu;       //  Context Menu

        // ----------------------------------------------------------------------------------------------------------------------
        // Get Data
        $scope.eventGetData = "productbenefitlevel:getdata";
        $scope.urlGetData = "ProductBenefitLevel/GetData";
        $scope.cvItemsName = "cvBenefitLevel";

        // Add New 
        $scope.eventRequestAddNew = "productbenefitlevel:request_addnew";
        $scope.titleAddNew = "msg_title_Insert_BenefitLevel";
        $scope.msgAddNew = "msg_msg_Request_InsertRecord";
        $scope.urlValidateAddNew = "ProductBenefitLevel/ValidateAddNew";
        $scope.urlAddNew = "ProductBenefitLevel/AddNew";

        // Update
        $scope.urlValidateUpdate = "ProductBenefitLevel/ValidateUpdate";
        $scope.urlUpdate = "ProductBenefitLevel/Update";

        // Delete 
        $scope.eventRequestDelete = "productbenefitlevel:request_delete";
        $scope.titleDelete = "msg_title_Delete_BenefitLevel";
        $scope.msgDelete = "msg_msg_Request_DeleteRecord";

        $scope.urlDelete = "ProductBenefitLevel/Delete";

        // Copy
        $scope.eventRequestCopy = "productbenefitlevel:request_copy";
        $scope.eventCopyDone = "productbenefitlevel:copy:done";
        $scope.titleCopy = "msg_title_Copy_BenefitLevel";
        $scope.msgCopy = "msg_msg_Request_CopyRecord";

        $scope.urlCopy = "ProductBenefitLevel/Copy";

        // ----------------------------------------------------------------------------------------------------------------------
        // Init Event Listener
        $scope.initEvtListener();
   
        // ----------------------------------------------------------------------------------------------------------------------
        // Get Data

        // Clean Data before getData
        $scope.getData_Clean = function () {
            $scope[$scope.cvItemsName] = [];
            $scope.selBenefitLevel = null;
            $scope.$broadcast("productcoverageoption:cleandata", null);
            $scope.$broadcast("productbenefitcodedesc:cleandata", null);
            $scope.$broadcast("producttakaful:cleandata", null);
        };

        // CallBack GetData 
        $scope.callback_GetData = function (response, option, option2) {

            // Fetch Data to related CollectionView
            _service.decryptFields(response.data);  // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection
            var data = _service.parseDateFormat(response.data);
            $scope.cvBenefitLevel = new wijmo.collections.CollectionView(data);

            // Highlight back to previous item in the datagrid.
            if (option != undefined) {
                _service.selectGridRecordByIdx($scope.dgBenefitLevel, $scope.cvBenefitLevel, option);
            }

            // Get Data after Copy Mode => prompt edit form and enter update mode
            if (option != undefined && option2 === "copy") {
                var index = _service.findGridRecordIndex($scope.cvBenefitLevel.items, option.field, option.id);
                if (index > -1) {
                    $scope.onClickUpdate(index);
                }
            }

        };

        // ----------------------------------------------------------------------------------------------------------------------
        // DataGrid Selection Changed  (Update Child DataGrids)
        $scope.selBenefitLevel = null;
        $scope.dgSelectionChanged = function (s, e) {
            if (e) {
                var row = e._rng._row;
                if (row > -1) {
                    $scope.selBenefitLevel = $scope.cvBenefitLevel.items[e._rng._row];
                    if ($scope.selBenefitLevel) {
                        var params = { benefitLevelId: $scope.selBenefitLevel.BenefitLevelId };
                        $scope.$broadcast("productcoverageoption:getdata", params);
                        $scope.$broadcast("productbenefitcodedesc:getdata", params);
                        $scope.$broadcast("producttakaful:getdata", params);
                    } 
                }
            }
        }


        // ----------------------------------------------------------------------------------------------------------------------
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
                case "edit":
                    $scope.onClickUpdate(row);
                    break;
                case "delete":
                    $scope.onClickDelete(row);
                    break;
            }
        };

        // ----------------------------------------------------------------------------------------------------------------------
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

        // Request Copy
        $scope.$on($scope.eventRequestCopy, function (s, e) {
            if (e > -1 ) {
                var benf = $scope.cvBenefitLevel.items[e];
                if (benf) {

                    $('html, body').css("cursor", "wait");      // 1.9.7.0 (2018-7-27)

                    $scope.operMode = _enum.CRUD.Create;
                    var copy = { benefit_level_id: benf.BenefitLevelId, product_id: benf.ProductId };  // refer to CopyBenefitLevelModel
                    var data = {
                        rec1: _service.encryptRecordFields(copy),       // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection
                        rec2: null
                    };
                    $http({
                        method: 'POST',
                        url: $scope.urlCopy,
                        headers: $scope.tokenHeader,
                        data: data
                    }).then(function (response) {
                        $('html, body').css("cursor", "auto");  // 1.9.7.0 (2018-7-27)

                        var data = response.data;
                        if (data.isOK) {
                            data.clickAction1 = $scope.eventCopyDone;
                            data.clickOption1 = data.data;
                        }
                        _service.promptMessageBox(data);
                    }, function (response) {
                        $('html, body').css("cursor", "auto");  // 1.9.7.0 (2018-7-27)
                        $scope.operMode = _enum.CRUD.Read;
                    });
                }
            }
        });
 
        // Copy Completed
        $scope.$on($scope.eventCopyDone, function (s, e) {
            if (e) {
                var params = {productId : $scope.Selected.ProductId};

                var option = null;
                if (e.new_benefitlevel)
                    option = { id: e.new_benefitlevel.BenefitLevelId, field: $scope.index_key };

                $scope.getData(params, option, "copy");     // option2 = "copy";

                if (e.selected)
                    _service.updateMasterSelected($scope, $scope.parent, _service.decryptRecordFields(e.selected));  // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection

                _service.initStage($scope, $scope.parent);

            //    $scope.operMode = _enum.CRUD.Read;

                // End of Process
                $scope.isRunning = false;
            }
        });

        // ----------------------------------------------------------------------------------------------------------------------
        // Add New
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
                rec1: _service.encryptRecordFields($scope.SubSelected),  // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection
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
                rec1: _service.encryptRecordFields($scope.SubSelected),  // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection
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


        // ------------------------------------------------------------------------------------------------------------------------
        // Horizontal Splitter Resize
        $("#BenefitPanelTop").resizable({
            handleSelector: ".splitter-horizontal",
            resizeWidth: false,
            onDrag: function (e, $el, newWidth, newHeight, opt) {
                
                // Make sure newHeight is set between the range 135-275px

                //console.log(newHeight);

                if (newHeight < 135.0)
                    newHeight = 135.0;
                else if (newHeight > 275.0)
                    newHeight = 275.0;

                $el.height(newHeight);


                // Datagrid Resize (height)
                $scope.dgSetup.height = newHeight - 75.0;


                // Refresh Data Grid
                if ($scope.cvBenefitLevel) {
                    $scope.cvBenefitLevel.refresh();
                }


                // Notify all children datagrids in accordion about resize
                $scope.$broadcast("benefit_spitter:resize", newHeight);


                // explicitly return **false** if you don't want 
                // auto-height computation to occur
                return false;

            }
        });



   

}]);



