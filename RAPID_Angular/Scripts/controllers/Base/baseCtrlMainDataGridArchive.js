'use strict';


app.controller('baseCtrlMainDataGridArchive', ['$filter', '_service', '$controller', '$rootScope', '$scope', '$compile', '$http',
    function ($filter, _service, $controller, $rootScope, $scope, $compile, $http) {
        $controller('baseCtrlMainDataGrid', { $scope: $scope });

        // 1.9.4.0 (2018-5-31)  Bug fix : collectionView use "items" instead of "sourceCollection"

        $scope.formId = 'temp_storage';
        $scope.cfgName = 'temp_storage';           // Set this field ; this is non-primary main form


        // ------------------------------------------------------------------------------------------------------------------
        // Grid Config
        $scope.dgSetup = {
            autoHeight: {
                isEnabled: true,
                minHeight: 500,
                offHeightAdj: 100,
                offHeightAdjSM: 100,
                offsetElements: ['#navContainer']
            },
            selMode: "Row"
        };


        $scope.titleDelete = "msg_title_DeleteArchiveFile";
        $scope.msgDelete = "msg_msg_ConfirmDeleteArchiveFile";


        // --------------------------------------------------------------------------------------------------------------------
        // Get Count
        $scope.getCount = function () {
            var count = 0;
            if ($scope.cvPaging) {
                if ($scope.cvPaging.items) {
                    count = $scope.cvPaging.items.length;
                }
            }
            return count;
        };

        //---------------------------------------------------------------------------------------------------------------------
        // Item Formatter
        $scope.dgItemFormatter = function (panel, r, c, cell) {
            if (panel.cellType == wijmo.grid.CellType.Cell) {
                var col = panel.columns[c];
                if (col._binding._path == 'file_name') {
                    var def = $scope.dgColumns.filter(function (x) { return x.binding == 'file_name' });
                    if (def[0]) {
                        if (def[0].href == true) {
                            var id = $scope.cvPaging.items[r].id;
                            cell.innerHTML = "<div><a ng-click='onDownloadFile(" + id + ")'>" + cell.innerHTML + "</a></div>";
                            $compile(cell)($scope);   // link element to $scope and then ng-click will work.   
                        }
                    }
                }
            }
        }

        // 2.1.0.0 (2020-9-8)   Change to Use DownloadFileByToken
        $scope.onDownloadFile = function (id) {
            if (id && $scope.cvPaging) {
                var files = $scope.cvPaging.items.filter(function (x) { return x.id == id });
                if (files.length > 0) {
                    var dl = {
                        file_name: files[0].file_name,
                        size: files[0].length,
                        path_arg: files[0].path_arg
                    };

                    var url = $scope.mvcController + '/DownloadFile_GetToken';
                    $http({
                        method: 'POST',
                        url: url,
                        headers: $scope.tokenHeader,
                        data: dl
                    })
                    .then(function (response) {
                        var data = _service.parseDateFormat(response.data);
                        if (data.token) {
                            _service.downloadFileByToken($scope.url.appPath, $scope.mvcController, data.token);
                        } else {
                            _service.promptMessageBox(data);
                        }
                    })
                     .finally(function () {
                     });


                    //_service.downloadFile(dl, $scope.url.appPath, $scope.mvcController, $scope.tokenHeader);
                }
            }
        }


        // ---------------------------------------------------------------------------------------------------------------------
        $scope.onValueChanged = function (newVal, oldVal) {
            // Do Nothing
        };

        $scope.onSelectAll = function () {
            if ($scope.cvPaging) {
                if ($scope.cvPaging.items) {
                    $scope.cvPaging.items.forEach(function (x) {
                        x.selected = true;
                    });
                }
                if (typeof $scope.cvPaging.refresh !== "undefined")        // 1.9.3.0 (2018-5-30)
                    $scope.cvPaging.refresh();
            }
        };

        $scope.onUnselectAll = function () {
            if ($scope.cvPaging) {
                if ($scope.cvPaging.items) {
                    $scope.cvPaging.items.forEach(function (x) {
                        x.selected = false;
                    });
                }
                if (typeof $scope.cvPaging.refresh !== "undefined")        // 1.9.3.0 (2018-5-30)
                    $scope.cvPaging.refresh();
            }
        };


        // ---------------------------------------------------------------------------------------------------------------------
        // Delete Files
        $scope.onDeleteFiles = function () {
            if ($scope.cvPaging) {
                if ($scope.cvPaging.items) {
                    var files = $filter('filter')($scope.cvPaging.items, { selected: true }, true);
                    if (files.length > 0) {
                        $scope.$emit("messageBox:show",
                        {
                            clickAction1: $scope.eventRequestDelete,
                            clickOption1: null,
                            convert: true,
                            icon: 'warning',
                            title: $scope.titleDelete,
                            content: $scope.msgDelete,
                            button1: 'btn_Yes',
                            button2: 'btn_No',
                            style_btn1: '',
                            style_btn2: ''
                        });
                    }
                }
            }
        };

        $scope.requestDelete = function (e) {
            if ($scope.cvPaging) {
                if ($scope.cvPaging.items) {
                    var files = $filter('filter')($scope.cvPaging.items, { selected: true }, true);
                    if (files.length > 0) {
                        var url = $scope.mvcController + "/DeleteArchiveFiles";
                        $http({
                            url: url,
                            method: "POST",
                            headers: $scope.tokenHeader,
                            data: { files: files }
                        })
                      .then(function (response) {
                          var data = response.data;
                          if (!data.isOK) {
                              _service.promptMessageBox(data);
                          }

                          $scope.initStage();
                          $scope.watchSelected = false;    //  Disable Watch before resuming original item
                          
                           var option = {
                                formId: $scope.formId
                            };
                            $scope.$emit('mainform:refreshdata', option);

                          //$scope.$emit('mainform:refreshdata', e);
                      })
                      .finally(function (response) {
                      });
                    }
                }
            }
        };

      


    }]);