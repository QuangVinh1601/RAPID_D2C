// add controller to app module
app.controller('appCtrlSystemSetting', ['$filter', '$controller', '$rootScope', '$scope', '$http', '$compile', '_service', '_enum',
    function($filter, $controller, $rootScope, $scope, $http, $compile, _service, _enum) {
        $controller('baseCtrlMainDataGrid', { $scope: $scope });

        // 1.9.4.0 (2018-5-31)  Bug fix : collectionView use "items" instead of "sourceCollection"

         if ($scope.$parent) {
             $scope.$parent.setShowSearchBar(false);
             $scope.$parent.setShowFooterBar(false);
        }

        $scope.mainGrid = null;

        // -----------------------------------------------------------------------------------------------------
        // Grid Config
        $scope.dgSetup = {
            autoHeight: {
                isEnabled: true,
                minHeight: 500,
                offHeightAdj: 105,
                offHeightAdjSM: 105,
            },
            selMode: "Row"
        };

        $scope.mvcController = "SystemSetting"
        $scope.master_index_key = "SysConfId";


        // -----------------------------------------------------------------------------------------------------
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

        // -----------------------------------------------------------------------------------------------------
        // DataGrid ItemFormatter
        // 2.2.0.0 (2021-10-16)     Masking ControlValue
        $scope.dgItemFormatter = function (panel, r, c, cell) {
            if (panel.cellType == wijmo.grid.CellType.Cell) {
                var col = panel.columns[c];
                if (col._binding._path == 'ControlValue') {

                    var row = panel.rows[r];
                    if (row) {
                        var data = row._data;
                        if (data) {
                            if (typeof data.isMasking != "undefined") {
                              
                                if (data.isMasking && cell.innerHTML) {
                                    if (!cell.innerHTML.match("<.*input.*type.*text.+?>")) {        // mask text if this not is input type=text
                                        var len = data.ControlValue.length;
                                        if (len > 0) {
                                            var mask_str = "";
                                            for (var i = 0; i < len; ++i) {
                                                mask_str += "*";
                                            }
                                            cell.innerHTML = mask_str;
                                            $compile(cell)($scope);
                                        }
                                    }
                                   
                                }
                            }
                        }
                    }

                    $(cell).addClass("grid-col-edit");
                } 
            } else if (panel.cellType == wijmo.grid.CellType.ColumnHeader) {            // Handler Later
                //var col = panel.columns[c];
                //if (col._binding._path == 'IsRefunded') {
                //    $(cell).addClass("grid-col-edit-header");
                //} else if (col._binding._path == 'RoP_Pct') {
                //    $(cell).addClass("grid-col-edit-header");

                //}
            } else if (panel.cellType == wijmo.grid.CellType.RowHeader && r > -1) {
                var row = panel.rows[r];
                if (row) {
                    var data = row._data;
                    if (data) {
                        if (data.isEdited) {
                            if (!angular.element(cell.innerHTML).hasClass('wj-glyph-pencil')) {     // if original glyph is pencil, it should be edit mode
                                cell.innerHTML = "<div><i class=\"fa fa-asterisk fa-sm\" style=\"color: rgb(22, 63, 94);\" ></i></div>";        // 2.0.3.0 (2019-1-8)
                            }
                        }
                    }
                }
            }
        };
        

        // ---------------------------------------------------------------------------------------------------------------------
        // CellEditEnding
        $scope.cellEditEnding = function (s, e) {
            if (s) {
                var index = e._rng._row;
                if (s.rows && index > -1) {
                    var rec = s.rows[index]._data;
                    if (rec) {
                        var newVal = rec.ControlValue;
                        var oldVal = s.activeEditor.value;
                        if (!angular.equals(newVal, oldVal)) {
                            rec.isEdited = true;
                            $scope.isEnabled = {
                                confirm: true,
                                cancel: true
                            };
                        }
                    }
                }
            }
        };

        // -----------------------------------------------------------------------------------------------------------------------
        // Click Confirm Button
        $scope.onClickConfirm = function () {
            $scope.$emit("messageBox:show",
               {
                   clickAction1: $scope.eventUpdate,
                   clickOption1: null,
                   convert: true,
                   icon: 'info',
                   title: 'msg_title_SystemSetting',
                   content: 'msg_msg_ConfirmSaveSystemSetting',
                   button1: 'btn_Yes',
                   button2: 'btn_No',
                   style_btn1: '',
                   style_btn2: ''
               });
        };
        $scope.eventUpdate = "systemsetting:update";
        $scope.update = function (e) {

            $('html, body').css("cursor", "wait");          // 1.9.7.0 (2018-7-27)

            // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection
            var data = _service.encryptRecordFieldsList($scope.cvPaging.items.filter(function (x) { return (x.isEdited == true); }));

            $http({
                method: 'POST',
                url: "SystemSetting/Update",
                headers: $scope.tokenHeader,
                data: { data: data }
            }).then(function (response) {
                $('html, body').css("cursor", "auto");      // 1.9.7.0 (2018-7-27)
                $scope.callback_Action(response.data);      // Generic CallBack Handle
            }, function (response) {
                $('html, body').css("cursor", "auto");      // 1.9.7.0 (2018-7-27)
            });
        };

        // ------------------------------------------------------------------------------------------------------------------------
        // Click Cancel Button
        $scope.eventCancel = "systemsetting:cancel";

        $scope.cancel = function (e) {
            $scope.refreshData();
        };

        // ------------------------------------------------------------------------------------------------------------------------
        // CallBack Action
        $scope.callback_Action = function (data) {

            if (!data.isOK) {
                _service.promptMessageBox(data);
            }

            $scope.refreshData();

        };

        $scope.refreshData = function () {

            // After Refresh Data, select the original record
            var e = {
                formId: $scope.formId,
                refresh: {
                    id: $scope.Selected.SysConfId,
                    field: 'SysConfId'
                }
            };

            $scope.initStage();
            $scope.watchSelected = false;    //  Disable Watch before resuming original item

            $scope.$emit('mainform:refreshdata', e);
        };


        // ------------------------------------------------------------------------------------------------------------------------
        // Run Init Event Listener
        $scope.initEvtListener();

    }]);
