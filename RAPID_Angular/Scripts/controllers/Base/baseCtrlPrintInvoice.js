app.controller('baseCtrlPrintInvoice', ['$filter', '$controller', '$scope', '$rootScope', '$http', '$compile', '_enum', '_service',
    function ($filter, $controller, $scope, $rootScope, $http, $compile, _enum, _service) {
        $controller('baseCtrlSubDataGrid', { $scope: $scope });

        $scope.dgc = null;

        // ------------------------------------------------------------------------------------------------------
        // Initialize Events Listener Overriden because add $scope.watch into initEvtListener()
        $scope.initEvtListener = function () {

            // --------------------------------------------------------------------------------------------------
            // Get Data Event
            if ($scope.eventGetData !== null) {
                $scope.$on($scope.eventGetData, function (s, e) {
                    $scope.getData(e);
                });
            }

            //// ------------------------------------------------------------------------------------------------
            //// Detect whenever check box is checked/unchecked.
            //if ($scope.watchField) {
            //    $scope.$watch($scope.watchField, function (newVal, oldVal, scope) {
            //        if (newVal && oldVal) {
            //            $scope.isEnabled.confirm = true;
            //            $scope.isEnabled.cancel = true;
            //            $scope.parent.$parent.lockScreen = true;                      // Lock
            //        }
            //    }, true);
            //}

        }


        // --------------------------------------------------------------------------------------------------------
        // Check Selected whenever ticked/unticked
        $scope.cellEditEnded = function (s, e) {
            if (s && e) {
                var row = e._rng._row;
                var col = e._rng._col;
                if (row > -1 && col > -1 && $scope[$scope.dgc]) {
                    var ctrl = $scope[$scope.dgc];
                    if (ctrl.dgc) {
                        var header = s._cols[col]._hdr;
                        var lst = $filter('filter')(ctrl.dgc, { header: header }, true);
                        if (lst.length > 0) {
                            var binding = lst[0].binding;
                            if (binding == "Selected") {
                                $scope.isEnabled.confirm = true;
                                $scope.isEnabled.cancel = true;
                                $scope.parent.$parent.lockScreen = true;                      // Lock
                            }
                        }
                    }
                }
            }

        };


        
        // -----------------------------------------------------------------------------------------------
        // ItemFormatter
        // Use "ItemFormatter"  better than by CellTemplate
        $scope.dgItemFormatter = function (panel, r, c, cell) {
            if (panel.cellType == wijmo.grid.CellType.Cell) {
                var col = panel.columns[c];
                if (col._binding._path == 'PrintedOnce') {
                    var cv = $scope[$scope.cvItemsName];
                    if (cv) {
                        var printed = cv._view[r].PrintedOnce;
                        var text = (printed) ? "Yes" : "No";
                        cell.innerHTML = "<div style=\"text-align: left;\"><span>" + text + "</span></div>";
                        $compile(cell)($scope);   // link element to $scope and then ng-click will work.  
                    }
                }
            } else if (panel.cellType == wijmo.grid.CellType.ColumnHeader) {
                var col2 = panel.columns[c];
                if (col2._binding._path == 'PrintedOnce') {
                    cell.innerHTML = "<div style=\"text-align: left;\"><span>" + cell.innerHTML + "</span></div>";
                    $compile(cell)($scope);   // link element to $scope and then ng-click will work.   
                }
            }
        };


        // -------------------------------------------------------------------------------------------------------
        // CANCEL

        // Click Cancel Button  
        $scope.onClickCancel = function () {
            _service.promptMessageBox(
            {
                clickAction1: $scope.eventCancel,
                clickOption1: null,
                convert: true,
                icon: 'warning',
                title: 'msg_title_Cancel_Changes',
                content: 'msg_msg_Cancel_LostChanges',
                button1: 'btn_Yes',
                button2: 'btn_No',
                style_btn1: '',
                style_btn2: ''
            });
        };

        // Cancel Action
        $scope.$on($scope.eventCancel, function (s, e) {
            $scope.initStage();
        });

        // --------------------------------------------------------------------------------------------------------
        // CONFIRM

        $scope.onClickConfirm = function () {
            $scope.update(null);
        };

        // ------------------------------------------------------------------------------------------------
        // Update
        $scope.update = function (e) {
            // Save Data
            var cv = $scope[$scope.cvItemsName];
            if (cv) {
                $('html, body').css("cursor", "wait");      // 1.9.7.0 (2018-7-27)
                var data = { rec1: cv.sourceCollection, rec2: null };
                $http({
                    method: 'POST',
                    url: $scope.urlUpdate,
                    headers: $scope.tokenHeader,
                    data: data
                }).then(function (response) {
                    $('html, body').css("cursor", "auto");  // 1.9.7.0 (2018-7-27)
                    var data = response.data;
                    if (!data.isOK) {
                        _service.promptMessageBox(data);
                    }
                    if (data.selected) {
                        _service.updateMasterSelected($scope, $scope.parent, data.selected);
                    }
                    $scope.initStage();
                }, function (response) {
                    $('html, body').css("cursor", "auto");  // 1.9.7.0 (2018-7-27)
                });
            }
        };

        // ------------------------------------------------------------------------------------------------
        // InitStage
        $scope.initStage = function () {
            var param = { policyId: $scope.Selected.PolicyId };
            $scope.getData(param);
            $scope.isEnabled.confirm = false;
            $scope.isEnabled.cancel = false;
            $scope.parent.$parent.lockScreen = false;                      
        };

    }]);