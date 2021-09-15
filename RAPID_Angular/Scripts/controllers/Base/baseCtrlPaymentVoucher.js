app.controller('baseCtrlPaymentVoucher', ['$filter', '$controller', '$rootScope', '$scope', '$http', '$compile', '_service', '_enum',
    function($filter, $controller, $rootScope, $scope, $http, $compile, _service, _enum) {
        $controller('baseCtrlMainDataGrid', { $scope: $scope });


        $scope.mainGrid = null;

        // ---------------------------------------------------------------------------------------------------------------------
        // Grid Config
        $scope.dgSetup = {
            autoHeight: {
                isEnabled: true,
                minHeight: 500,
                offHeightAdj: 110,
                offHeightAdjSM: 110,
            },
            selMode: "Row"
        };


        $scope.showAllRec = false;
        $scope.pvs = [];                        // Shared Use



        // ---------------------------------------------------------------------------------------------------------------------
        $scope.onValueChanged = function (newVal, oldVal) {
            // Do Nothing
        };

        $scope.onSelectAll = function () {
            if ($scope.cvPaging) {
                if ($scope.cvPaging.sourceCollection) {
                    $scope.cvPaging.sourceCollection.forEach(function (x) {
                        x.Selected_ = true;
                    });
                }
                if (typeof $scope.cvPaging.refresh !== "undefined")        // 1.9.3.0 (2018-5-30)
                    $scope.cvPaging.refresh();
            }
        };

        $scope.onUnselectAll = function () {
            if ($scope.cvPaging) {
                if ($scope.cvPaging.sourceCollection) {
                    $scope.cvPaging.sourceCollection.forEach(function (x) {
                        x.Selected_ = false;
                    });
                }
                if (typeof $scope.cvPaging.refresh !== "undefined")        // 1.9.3.0 (2018-5-30)
                    $scope.cvPaging.refresh();
            }
        };



        // -----------------------------------------------------------------------------------------------------------------------
        // CallBack Action
        $scope.callback_Action = function (data) {

            if (!data.isOK) {
                _service.promptMessageBox(data);
            }

            $scope.initStage();
            $scope.watchSelected = false;    //  Disable Watch before resuming original item
            var option = {
                formId: $scope.formId,
            };
            $scope.$emit('mainform:refreshdata', option);

        };




        // -----------------------------------------------------------------------------------------------------------------------
        // ItemFormatter
        // Use "ItemFormatter"  better than by CellTemplate
        $scope.dgItemFormatter = function (panel, r, c, cell) {
            if (panel.cellType == wijmo.grid.CellType.Cell) {
                var ofs1 = ["MaxApprovalAmount",
                            "Tabarru_Fund",
                            "PA_Fund",
                            "ShareHolder_Fund"];

                var ofs2 = ["SurrenderFeeTotal"];

                var col = panel.columns[c];
                var path = col._binding._path;

                if (_service.contains(ofs1, path)) {
                    $(cell).addClass("grid-col-blue-text");
                } else if (_service.contains(ofs2, path)) {
                    // Clear content if amount = 0.00 for SurrenderFeeTotal, SurrenderFee and SurrenderFeeTax
                    var row = panel.rows[r];
                    if (row) {
                        var rec = row._data;
                        if (rec) {
                            var amount = rec[path];
                            if (amount === 0.00) {
                                cell.innerHTML = "";
                            }
                        }
                    }
                    $(cell).addClass("grid-col-red-text");
                } else if (path == 'PolicyNumber') {
                    var def = $scope.dgColumns.filter(function (x) { return x.binding == 'PolicyNumber' });
                    if (def[0]) {
                        if (def[0].href == true) {
                            var id = $scope.cvPaging._view[r].PolicyId_;
                            if (id) {
                                cell.innerHTML = "<div><a ng-click='onPolicyClick(" + id + ")'>" + cell.innerHTML + "</a></div>";
                                $compile(cell)($scope);   // link element to $scope and then ng-click will work.   
                            }
                        }
                    }
                } else if (path == 'ClaimNumber') {
                    var def = $scope.dgColumns.filter(function (x) { return x.binding == 'ClaimNumber' });
                    if (def[0]) {
                        if (def[0].href == true) {
                            var id = $scope.cvPaging._view[r].ClaimId_;
                            if (id) {
                                cell.innerHTML = "<div><a ng-click='onClaimClick(" + id + ")'>" + cell.innerHTML + "</a></div>";
                                $compile(cell)($scope);   // link element to $scope and then ng-click will work.   
                            }
                        }
                    }
                } else if (path == 'OFS_InvoiceNumber') {
                    cell.innerHTML = "<div><a ng-click='onInvoiceNumberClick()'>" + cell.innerHTML + "</a></div>";
                    $compile(cell)($scope);   // link element to $scope and then ng-click will work.   
                }
            }
        };

        $scope.onPolicyClick = function (id) {
            var url = $scope.url.appPath + "Policy?id=" + id;
            window.location.href = encodeURI(url);
        };

        $scope.onClaimClick = function (id) {
            var url = $scope.url.appPath + "Claim?id=" + id;
            window.location.href = encodeURI(url);
        };

        $scope.onInvoiceNumberClick = function () {
            if ($scope.Selected) {
                $scope.getAltAccount($scope.Selected.BillingId_, $scope.Selected.ClaimPaymentOFSId_);
                _service.showPopup($scope.edit_details);
            }
        };

        // -----------------------------------------------------------------------------------------------------------------------
        // Close

        $scope.onClose = function (s, e) {
            _service.hidePopup($scope.edit_details);
        };

        // -----------------------------------------------------------------------------------------------------------------------
        // Get EPAY account by BillingId
        $scope.altAccount = null;
        $scope.getAltAccount = function (billingId, claimPaymentOFSId) {
            $scope.altAccount = null;
            var url = $scope.mvcController + '/GetAltAccount';
            $http({
                method: 'POST',
                url: url,
                headers: $scope.tokenHeader,
                data: { billingId: billingId, claimPaymentOFSId: claimPaymentOFSId }
            }).then(function (response) {
                if (response.data) {
                    $scope.altAccount = response.data;
                }
            }, function (response) {

            });
        };
  

        // -----------------------------------------------------------------------------------------------------------------------
        function GetOFSPaymentMethod_Key(value) {
            var key = null;
            if (value && $scope.lov_ofspaymentmethod) {
                var lst = $filter('filter')($scope.lov_ofspaymentmethod, { value: value }, true);
                if (lst.length > 0)
                    key = lst[0].key;
            }
            return key;
        };

        $scope.isOFSPaymentMethod = function (v, k) {
            var ret = false;
            if (v && k) {
                if (k == GetOFSPaymentMethod_Key(v))
                    return true;
            }
            return ret;
        }


    }]);