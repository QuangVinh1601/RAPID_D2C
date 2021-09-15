app.controller('baseCtrlCorrespondence', ['Upload', '$timeout', '$filter', '$controller', '$rootScope', '$scope', '$http', '$compile', '_service', '_enum',
    function (Upload, $timeout, $filter, $controller, $rootScope, $scope, $http, $compile, _service, _enum) {
        $controller('appCtrlTaskForm', { $scope: $scope });

        // 1.9.4.0 (2018-5-31)  Bug fix : collectionView use "items" instead of "sourceCollection"


        $scope.isGetProcessLog = false;                  // 1.9.9.0 (2018-8-7)   No Need 

        $scope.cvHistories = [];

        $scope.dgSetupHistories = {
            autoHeight: {
                isEnabled: true,
                minHeight: 320,
                offHeightAdj: 100,
                offHeightAdjSM: 100,
                offsetElements: ['#correspondence_select']
            },
            selMode: "Row"
        };

        // ----------------------------------------------------------------------------------------------------------------------------------
        // Get History
        $scope.getHistory = function () {
            $('html, body').css("cursor", "wait");  // 1.9.7.0 (2018-7-27)
            $scope.cvHistories = [];
            var url =  "Correspondence/GetHistory";
            $http({
                method: 'POST',
                url: url,
                headers: $scope.tokenHeader,
                data: null
            }).then(function (response) {
                var data = _service.parseDateFormat(response.data);
                $scope.cvHistories = new wijmo.collections.CollectionView(data);
                $scope.promptInitMsg();             // 1.9.3.0 (2018-5-30)   workaround  
                $('html, body').css("cursor", "auto");  // 1.9.7.0 (2018-7-27)
            }, function (response) {
                $('html, body').css("cursor", "auto");  // 1.9.7.0 (2018-7-27)
            });
        };


        // -----------------------------------------------------------------------------------------------------------------
        // Item Formatter History
        $scope.dgItemFormatterHistory = function (panel, r, c, cell) {
            if (panel.cellType == wijmo.grid.CellType.Cell) {
                var col = panel.columns[c];
                if (col._binding._path == 'FileName') {
                    var def = $scope.dgcHistories.filter(function (x) { return x.binding == 'FileName' });
                    if (def[0]) {
                        if ($scope.cvHistories) {
                            if ($scope.cvHistories.items) {
                                var id = $scope.cvHistories.items[r].ID;
                                var ext = $scope.cvHistories.items[r].FileExtension.toLowerCase();
                                var icon = "<i class=\"fa fa-file-o\" style=\"padding: 0px 7px;font-size:1em;color:black;\"></i>";
                                switch (ext) {
                                    case ".pdf":
                                        icon = "<i class=\"fa fa-file-pdf-o\" style=\"padding: 0px 7px;font-size:1em;color:red;\"></i>";
                                        break;
                                    case ".doc":
                                    case ".docx":
                                        icon = "<i class=\"fa fa-file-word-o\" style=\"padding: 0px 7px;font-size:1em;color:rgb(43,87,154);\"></i>";
                                        break;
                                    case ".csv":
                                    case ".xls":
                                    case ".xlsx":
                                        icon = "<i class=\"fa fa-file-excel-o\" style=\"padding: 0px 7px;font-size:1em;color:rgb(33,115,70);\"></i>";
                                        break;
                                    case ".txt":
                                        icon = "<i class=\"fa fa-file-text\" style=\"padding: 0px 7px;font-size:1em;color:rgb(79, 159, 207);\"></i>";
                                        break;
                                    case ".zip":
                                    case ".rar":
                                        icon = "<i class=\"fa fa-file-archive-o\" style=\"padding: 0px 7px;font-size:1em;color:#eaa300;\"></i>";
                                        break;
                                }

                                if (def[0].href == true) {
                                    cell.innerHTML = "<div>" + icon + "<a ng-click=\"onClickFileName(" + id + ")\">" + cell.innerHTML + "</a></div>";
                                } else {
                                    cell.innerHTML = "<div>" + icon + "<span>" + cell.innerHTML + "</span></div>";
                                }

                                $compile(cell)($scope);   // link element to $scope and then ng-click will work.   

                            }
                        }
                    }
                }
            }
        }

        // 2.1.0.0 (2020-9-8)   Change to Use DownloadFileByToken
        $scope.onClickFileName = function (id) {
            if (id && $scope.cvHistories) {
                if ($scope.cvHistories.items) {
                    var selected = $scope.cvHistories.items.filter(function (x) {
                        return (x.ID == id);
                    });
                    if (selected.length > 0) {
                        var corr = {
                            path_arg: "ServerCorrExcelPath",
                            file_name: selected[0].FileName
                        };
                       
                        var url = $scope.mvcController + '/DownloadFile_GetToken';
                        $http({
                            method: 'POST',
                            url: url,
                            headers: $scope.tokenHeader,
                            data: corr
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

                    }
                }
            }
        }

       


        // ----------------------------------------------------------------------------------------------------------------------------------
        // 
        $scope.onSelectAll = function () {
            if ($scope.cvHistories) {
                if ($scope.cvHistories.items) {
                    $scope.cvHistories.items.forEach(function (x) {
                        x.Cleared = true;
                    });
                }
                if (typeof $scope.cvHistories.refresh !== "undefined")        // 1.9.3.0 (2018-5-30)
                    $scope.cvHistories.refresh();
            }
        };

        $scope.onUnselectAll = function () {
            if ($scope.cvHistories) {
                if ($scope.cvHistories.items) {
                    $scope.cvHistories.items.forEach(function (x) {
                        x.Cleared = false;
                    });
                }
                if (typeof $scope.cvHistories.refresh !== "undefined")        // 1.9.3.0 (2018-5-30)
                    $scope.cvHistories.refresh();
            }
        };

        // --------------------------------------------------------------------------------------------------------------------
        // Get Count
        $scope.getCount = function () {
            var count = 0;
            if ($scope.cvHistories) {
                if ($scope.cvHistories.items) {
                    count = $scope.cvHistories.items.length;
                }
            }
            return count;
        };

        // Get Count Selected
        $scope.getCountSelected = function () {
            var count = 0;
            if ($scope.cvHistories) {
                if ($scope.cvHistories.items) {
                    var selected = $scope.cvHistories.items.filter(function (x) {
                        return (x.Cleared == true);
                    });
                    count = selected.length;
                }
            }
            return count;
        };

        // ----------------------------------------------------------------------------------------------------------------------------------
        // Clear Selected Correspondence
        $scope.eventClearSelected = "correspondence:clearselected";

        $scope.onClearSelected = function () {
            if ($scope.getCountSelected() > 0) {
                $scope.requestAction($scope.eventClearSelected, "msg_title_ClearCorrespondence", "msg_msg_ConfirmClearCorrespondenceHistory");
            }
        };

        $scope.$on($scope.eventClearSelected, function (s, e) {
            $scope.doClearCorrespondence(false);     // Clear Selected
        });

        // ----------------------------------------------------------------------------------------------------------------------------------
        // Clear All Correspondences
        $scope.eventClearAll = "correspondence:clearall";

        $scope.onClearAll = function () {
            var count = $scope.getCount();
            if (count > 0) {
                var content = "msg_msg_ConfirmClearAllCorrespondence_WFC" + "|" + count;
                $scope.requestAction($scope.eventClearAll, "msg_title_ClearCorrespondence", content);
            }
        };

        $scope.$on($scope.eventClearAll, function (s, e) {
            $scope.doClearCorrespondence(true);     // Clear All
        });

        // ----------------------------------------------------------------------------------------------------------------------------------
        // Clear Correspondence
        $scope.doClearCorrespondence = function (bAll) {
            if ($scope.cvHistories) {
                if ($scope.cvHistories.items) {

                    // Preparing data
                    var docs = [];
                    var selected = (bAll) ? $scope.cvHistories.items :
                                            $scope.cvHistories.items.filter(function (x) { return (x.Cleared == true); });
                    var len_l = selected.length;
                    for (j = 0; j < len_l; ++j) {
                        var doc = {
                            doc_id: selected[j].ID,
                            doc_filename: selected[j].FileName
                        };
                        docs.push(doc);
                    }

                    // Request to clear
                    $http({
                        method: 'POST',
                        url:  "Correspondence/ClearCorrespondenceHistory",
                        headers: $scope.tokenHeader,
                        data: { docs: docs }
                    }).then(function (response) {
                        var data = _service.parseDateFormat(response.data);
                        if (!data.isOK) {
                            _service.promptMessageBox(data);
                        }
                        $scope.getCorrspondenceProduct();
                        $scope.getHistory();
                    }, function (response) {

                    });

                }
            }
        };


        // --------------------------------------------------------------------------------------------------------------------------------
        // 2.0.6.0 (2019-3-28)   Missing Function
        $scope.getCorrspondenceProduct = function () {
            // Override by the derived controller
        };

    }]);