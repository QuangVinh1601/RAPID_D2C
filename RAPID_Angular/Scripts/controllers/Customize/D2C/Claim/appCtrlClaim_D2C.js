
// add controller to app module
app.controller('appCtrlClaim_D2C', ['$interval', '$filter', '$controller', '$rootScope', '$scope', '$http', '$compile', '_service', '_enum',
    function ($interval, $filter, $controller, $rootScope, $scope, $http, $compile, _service, _enum) {
        $controller('appCtrlClaim', { $scope: $scope });


        // ---------------------------------------------------------------------------------------------------------------------
        // Home Content Address Tab
        $scope.showTabHomeContactAddr = function () {
            var ret = false;
            if ($scope.getDetailsSubForm() === "partial_details_homecontent_forms") {
                ret = true;
            } else {
                // As the Tab will be hidden, turn to Details Tab if current active tab is "tab_home_content_addr".
                ret = false;

                // 2.3.0 Bootstrap upgrade 5  (li.active => a.active)
                var anchor = $('#MainTab a.active');
                if (anchor) {
                    if (anchor[0].id === "a_tab_home_content_addr") {
                        $('#MainTab li:eq(0) a').tab('show');
                    }
                }
            }
            return ret;

        };

        // ------------------------------------------------------------------------------------------------------------------------
        // 2.0.12.0 (2020-1-17)
        // 2.1.2.0  (2021-3-1)    BSOMPO Customization
        $scope.getDetailsData_Customize = function (rec, bForceToGet) {
            // 2.3.2.0 (2025-6-7) BSOMPO NOT USE
            //if (rec) {
            //    $scope.getIndemnity(rec.ClaimId);
            //}
        };

        // ------------------------------------------------------------------------------------------------------------------------
        // 2.0.12.0 (2020-1-17)
        // 2.1.3.0  (2021-4-13)
        $scope.indemnity_grp = [];
        $scope.indemnity_grp_filter = [];
        $scope.is_indemnity = false;
        $scope.indemnity = {
            edit_form: null,
            reminder_amount: null,
            pol_anniversary_date: null
        };

        $scope.cvScaleOfIndemnity = null;

        $scope.getIndemnity = function (claimId) {
            $scope.indemnity_grp = [];
            $scope.indemnity_grp_filter = [];
            $scope.is_indemnity = false;
            $scope.cvScaleOfIndemnity = null;
            $scope.indemnity.reminder_amount = null;
            $scope.indemnity.pol_anniversary_date = null;
            var params = { claimId: claimId };

            $http({
                url: "Claim/GetIndemnity",
                method: "POST",
                data: params,
                headers: $scope.tokenHeader
            })
            .then(function (response) {
                var data = response.data;
                if (data.result) {
                    $scope.indemnity_grp = data.result;
                    $scope.is_indemnity = (data.result.length > 0);
                    $scope.filterIndemnityGroup();
                }
                if (data.reminder_amount) {
                    $scope.indemnity.reminder_amount = data.reminder_amount;
                }
                if (data.pol_anniversary_date) {
                    $scope.indemnity.pol_anniversary_date = data.pol_anniversary_date;
                }
            })
            .finally(function () {
            });
        };

        $scope.filterIndemnityGroup = function () {
            $scope.indemnity_grp_filter = [];
            if ($scope.is_indemnity) {
                $scope.indemnity_grp_filter = $scope.indemnity_grp.filter(function (x) {
                    return x.Items.some(function (y) {
                        return y.IsSelected == true;
                    });
                });
            }
        };

        $scope.onOpenEditIndemnity = function () {
            _service.showPopup($scope.indemnity.edit_form);
        };

        $scope.totalSum_Indemnity = function () {
            var total = 0;
            if ($scope.indemnity_grp) {
                $scope.indemnity_grp.forEach(function (x) {
                    if (x.Items) {
                        x.Items.forEach(function (y) {
                            if (y.IsSelected) {
                                total = total + y.Amount;
                            }
                        });
                    }
                });
            }
            return (total > 100) ? 100 : total;     // Not Exceed 100%
        };

        $scope.heightIndemnityList = function () {
            var heightBrowser = isNaN(window.innerHeight) ? window.clientHeight : window.innerHeight;
            var height = heightBrowser - 150.0;
            return height;
        };

        $scope.onClickCancel_Indemnity = function () {
            $scope.getIndemnity($scope.Selected.ClaimId);
            _service.hidePopup($scope.indemnity.edit_form);
        };

        // 2.0.12.0 (2020-2-3)
        $scope.onClickConfirm_Indemnity = function (s,e) {
            $('html, body').css("cursor", "wait");      // 1.9.7.0 (2018-7-27)
           
            var data = {
                rec1: _service.encryptRecordFields($scope.SelectedDetails),     // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection
                rec2: $scope.indemnity_grp
            };
            $http({
                method: 'POST',
                url: 'Claim/ValidateIndemnity',
                headers: $scope.tokenHeader,
                data: data
            }).then(function (response) {
                $('html, body').css("cursor", "auto");  // 1.9.7.0 (2018-7-27)
                var data = response.data;
                if (!data.isOK) {
                    _service.promptMessageBox(data);
                } else {
                    $scope.SelectedDetails.ClaimReason = Math.random().toString(36).slice(-5);      // put dummy text here to enable confirm button
                    $scope.SelectedDetails.ClaimAmountPercent = $scope.totalSum_Indemnity();
                    $scope.onAmountPercentChanged();
                    $scope.filterIndemnityGroup();   // Refresh
                    _service.hidePopup($scope.indemnity.edit_form);
                }
            }, function (response) {
                $('html, body').css("cursor", "auto");  // 1.9.7.0 (2018-7-27)
            });
        };

        // ------------------------------------------------------------------------------------------------------------------------
        // 2.0.12.0 (2020-2-25)
        $scope.urlUpdate = 'Claim/Update_D2C';
        $scope.urlUpdateValidate = 'Claim/ValidateUpdate_D2C';

        $scope.getUpdateData = function () {
            var options = [];
            options.push({ key: "form", value: $scope.getDetailsSubForm() });
            return {
                rec1: _service.encryptRecordFields($scope.SelectedDetails),     // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection
                rec2: options,
                rec3: $scope.indemnity_grp
            };
        };

        // ------------------------------------------------------------------------------------------------------------------------
        // 2.0.12.0 (2020-2-25)
        $scope.lossFormDummyHeight = function () {
            return ($scope.is_indemnity) ? 50 : 100;
        };

        // ------------------------------------------------------------------------------------------------------------------------
        // 2.0.12.0 (2020-2-27)
        // 2.1.3.0  (2021-4-8)
        $scope.enableIndemnity = function () {
            // return !($scope.Selected.AssessmentStatus_Key === 'IDX_CLAIMASSESSMENTSTATUS_APPROVED');
            return ($scope.Selected.AssessmentStatus_Key === 'IDX_CLAIMASSESSMENTSTATUS_RECORDCREATED') || 
                   ($scope.Selected.AssessmentStatus_Key === 'IDX_CLAIMASSESSMENTSTATUS_PENDING');
        };

        // ------------------------------------------------------------------------------------------------------------------------
        // 2.1.3.0 (2021-4-9)
        $scope.tpd_Note = function () {
            return _service.loadResourceString("str_ClaimIndemnity_Adj_Amount_Percentage_Note");
        };

       
        $scope.isExcessAmount = function () {
            var ret = false;
            if ($scope.SelectedDetails) {
                if ($scope.indemnity.reminder_amount !== "undefined" &&
                   $scope.SelectedDetails.TotalClaimsAmount !== "undefined") {
                    ret = ($scope.SelectedDetails.TotalClaimsAmount > $scope.indemnity.reminder_amount);
                }
            }
            return ret;
        };

        $scope.$on("claim:set_claim_amount_pecentage", function (s, e) {
            if ($.isNumeric(e)) {
                $scope.SelectedDetails.ClaimAmountPercent = e;
                $scope.onAmountPercentChanged();

                setTimeout(function () {                    // 2.0.9.0 (2019-11-6)
                     $("#claim_amount_pecentage").select();
                }, 250);
            }
        });

        $scope.showDiffPerct = function () {
            var ret = false;
            if ($scope.SelectedDetails) {       // 2.1.3.0 (2021-5-11)
                var total = $scope.totalSum_Indemnity();
                if (total > 0 && $scope.SelectedDetails.ClaimAmountPercent) {           
                    ret = ($scope.SelectedDetails.ClaimAmountPercent !== total);
                }
            }
            return ret;
        };

    }]);
