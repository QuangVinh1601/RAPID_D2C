app.controller('baseCtrlClaimInsert', ['$filter', '$controller', '$scope', '$rootScope', '$http', '$compile', '_enum', '_service',
    function ($filter, $controller, $scope, $rootScope, $http, $compile, _enum, _service) {


        $scope.editFormName = "edit_claim";         //  Refer to Edit Form Name

        $scope.operMode = _enum.CRUD.Read;

        $scope.SubSelected = null;

        // Lock Button (or Control) if Update Data in Progress
        $scope.isRunning = false;

        // --------------------------------------------------------------------------------------------------------------------------
        $scope.claim = {
            fromPolicy: false,

            PolicyId: null,
            PolicyNumber: null,
            insuredtype_id: null,
            isEnabledFurtherCase: false,

            cbInsuredId: null,
            cbClaimantId: null,
            cbClaimNatureBenefitId: null,

            subtype: null,          // 2.0.12.0 (2020-1-8)
            hasSubType: null        // 2.0.12.0 (2020-1-8)

        };

        
        if ($scope.master_index_key === "PolicyId") {
            $scope.claim.fromPolicy = true;
        }

        // --------------------------------------------------------------------------------------------------------------------------
        // Policy Search
        $scope.policySearch = {
            field: "PolicyNumber",
            type: "String",
            parameter: null
        };
        $scope.policySearch.cvlist = [];
        $scope.policySearch.Selected = null;

        $scope.onPolicySearching = function () {

            var parameter = null;
            if ($scope.policySearch.type === "DateTime")
                parameter = _service.formatDate($scope.policySearch.parameter);
            else
                parameter = $scope.policySearch.parameter;

            //alert(parameter);

            var data = {
                field: $scope.policySearch.field,
                type: $scope.policySearch.type,
                parameter: parameter
            };

            // 2.1.4.0 (2021-7-25)
            var url = "PolicyClaim/SearchPolicy";
            $http({
                url: url,
                method: "POST",
                data: data,
                headers: $scope.tokenHeader
            })
             .then(function (response) {
                 $scope.policySearch.cvlist = _service.parseDateFormat(response.data);
             })
             .catch(function (error) {

             })
              .finally(function () {

              });
        };

        // 2.0.5.0 (2019-3-12)
        $scope.onPressKeyPolicySearching = function (event) {
            var code = event.keyCode;
            if (code == 13) {           // Only Capture ENTER
                $scope.onPolicySearching();
            }
        };

        $scope.onDblClickPolicyList = function () {

            var content = "msg_msg_Confirm_Claim_PolicySearch" + "|" + $scope.policySearch.Selected.PolicyNumber;

            $scope.$emit("messageBox:show",
            {
                 clickAction1: "claiminsert:policy_selected",
                 clickOption1: $scope.policySearch.Selected,
                 convert: true,
                 icon: 'warning',
                 title: 'msg_title_Insert_Claim',
                 content: content,
                 button1: 'btn_Yes',
                 button2: 'btn_No',
                 style_btn1: '',
                 style_btn2: ''
             });

        }

        $scope.$on("claiminsert:policy_selected", function (s, e) {

            // pass selected record 
            $scope.claim.PolicyId = e.PolicyId;
            $scope.claim.PolicyNumber = e.PolicyNumber;

            if ($scope.claim.searchCtrl)
                $scope.claim.searchCtrl.hide();

            var param = { policyId: e.PolicyId };
            $scope.getClaimNewRecord(param);


        });

        $scope.onPolicySearchFieldChanged = function () {
            if (($scope.policySearch.field) && $scope.lov_search_pol) {
                var lst = $filter('filter')($scope.lov_search_pol, { field: $scope.policySearch.field }, true);
                if (lst.length > 0) {
                    var rec = lst[0];
                    $scope.policySearch.type = rec.type;

                    if ($scope.policySearch.type === "Boolean")
                        $scope.policySearch.parameter = true;
                    else if ($scope.policySearch.type === "DateTime")
                        $scope.policySearch.parameter = $scope.today;
                    else
                        $scope.policySearch.parameter = null;
                }
            }
        };

        // 2.1.5.0 (2021-8-25)
        $scope.hidePopupControls = function () {
            if ($scope.claim.searchCtrl.isVisible) {
                $scope.claim.searchCtrl.hide();
            }
            if ($scope.dialogs.timepicker.isVisible) {
                $scope.dialogs.timepicker.hide();
            }
        };

        // ------------------------------------------------------------------------------------------------------------------------
        // Benefit Code DataList
        $scope.cvBenefitCode = null;

        $scope.dgSetup_BenefitCode = {
            height: "100px",
            selMode: "Row"
        };

        $scope.dgColumns_BenefitCode = [];

        // ------------------------------------------------------------------------------------------------------------------------
        // Related Case DataList
        $scope.cvRelatedCase = null;

        $scope.dgSetup_RelatedCase = {
            height: "150px",
            selMode: "Row"
        };

        $scope.dgColumns_RelatedCase = [];

        $scope.groupRelatedCase = [];

        // ------------------------------------------------------------------------------------------------------------------------
        // Request New Add 
        $scope.$on("claiminsert:request_addnew", function (s, e) {

            // Init
            $scope.isRunning = false;
            $scope.claim.PolicyId = null;
            $scope.claim.PolicyNumber = null;
            $scope.claim.insuredtype_id = null;
            $scope.claim.isEnabledFurtherCase = false;
            $scope.claim.hasSubType = null;         // 2.0.12.0 (2020-1-8)
            $scope.claim.subtype = null;            // 2.0.12.0 (2020-1-8)

            if ($scope.lov_clm_insured)
                $scope.lov_clm_insured = [];
            if ($scope.lov_clm_claimant)
                $scope.lov_clm_claimant = [];
            if ($scope.lov_clm_claimnaturebenefit)
                $scope.llov_clm_claimnaturebenefit = [];


            var params = {};
            if ($scope.claim.fromPolicy) {
                var params = { policyId: $scope.Selected.PolicyId };            // Policy
                $scope.claim.PolicyNumber = $scope.Selected.PolicyNumber;
            }

            // ------------------------------------------------------------------------
            $scope.getClaimNewRecord(params);


        });

        // ------------------------------------------------------------------------------------------------------
        // Request Copy Event
        $scope.$on("claiminsert:request_copy", function (s, e) {
            if (e) {

                $scope.isRunning = false;

                $scope.claim.PolicyNumber = $scope.Selected.PolicyNumber;

                var policy_id = ($scope.claim.fromPolicy) ? $scope.Selected.PolicyId : $scope.Selected.PolicyId_;

                var params = { policyId: policy_id, claimId: e.ClaimId, claimNumber: e.ClaimNumber };

                // -----------------------------------------------------------------------
                // Init Data
                $scope.initData(e.ClaimId);     // insert Source ClaimId

                // -----------------------------------------------------------------------
                // Clean Previous Data
                $scope.cleanOldData();

                _service.ajax('GET', $scope.url.appPath, "PolicyClaim", "NewRecord", $scope.tokenHeader, params).then(function (data) {
                    if (data) {

                        $scope.operMode = _enum.CRUD.Copy;

                        $scope.initEditFormData(data);

                        _service.showPopup($scope[$scope.editFormName]);

                    }
                });

            }

        });

        // -------------------------------------------------------------------------------------------------------
        // Confirm Button
        $scope.onClickConfirm = function (s, e) {

            // Hide Contact Search Box
            $scope.hidePopupControls();

            if (angular.equals($scope.operMode, _enum.CRUD.Create)) {
                $scope.confirmAddNew();
            } else if (angular.equals($scope.operMode, _enum.CRUD.Copy)) {
                $scope.confirmAddNew();
            }
        }

        $scope.confirmAddNew = function () {

            $scope.isRunning = true;

            $http({
                method: 'POST',
                url: "PolicyClaim/AddNew",
                headers: $scope.tokenHeader,
                data: GetQueryData()
            }).then(function (response) {
                var data = response.data;

                if (!data.isOK) {
                    if (data.skipValidate) {
                        $scope.SubSelected.SkipValidate = data.skipValidate;        //
                    }
                    _service.promptMessageBox(data);
                } else {
                    if (data.new_clm_id) {
                        var qs = "id=" + data.new_clm_id + "&newInsert=true";
                        $scope.LocHrefWithToken(qs, "Claim");                 // Go to Claim
                    }
                }

                 $scope.isRunning = false;
            }, function (response) {

            });
        };

        $scope.getClaimNewRecord = function (params) {
            // -----------------------------------------------------------------------
            // Init Data
            $scope.initData();

            // -----------------------------------------------------------------------
            // Clean Previous Data
            $scope.cleanOldData();


            _service.ajax('GET', $scope.url.appPath, "PolicyClaim", "NewRecord", $scope.tokenHeader, params).then(function (data) {
                if (data) {

                    $scope.operMode = _enum.CRUD.Create;

                    $scope.initEditFormData(data);

                    _service.showPopup($scope[$scope.editFormName]);

                }
            });

        };

        // -------------------------------------------------------------------------------------------------------
        // Cancel Button
        $scope.onClickCancel = function (s, e) {

            // Hide Policy Search Box
            $scope.hidePopupControls();

            // Refresh Data
            if ($scope.claim.fromPolicy) {
                var params = { policyId: $scope.Selected.PolicyId };
                $scope.$emit("policyclaim:getdata", params);

            }

            _service.hidePopup($scope[$scope.editFormName]);
            $scope.operMode = _enum.CRUD.Read;
        };




        // ------------------------------------------------------------------------------------------------------------------------
        // Common Function
        // 2.0.12.0 (2020-1-9)  ClaimSubType
        function GetQueryData() {

            var rec1 = $scope.SubSelected;

            // 2.0.12.0 (2020-1-9)
            if (typeof rec1.ClaimSubType !== "undefined") {
                rec1.ClaimSubType = ($scope.claim.subtype) ? $scope.claim.subtype.id : null;
            }

            var rec2 = null;
            if ($scope.cvBenefitCode)
                rec2 = $scope.cvBenefitCode.sourceCollection;

            var rec3 = null;
            if ($scope.groupRelatedCase)
                rec3 = $scope.groupRelatedCase;

            var rec4 = null;
            if ($scope.editItem.options)
                rec4 = $scope.editItem.options;

            var data = {
                rec1: rec1,
                rec2: rec2,
                rec3: rec3,
                rec4: rec4
            };
            return data;
        };

        $scope.cleanOldData = function () {

            // Futher case
            $scope.claim.isEnabledFurtherCase = false;

            $scope.claim.hasSubType = null;         // 2.0.12.0 (2020-1-8)
            $scope.claim.subtype = null;            // 2.0.12.0 (2020-1-8)
            $scope.lov_claimsubtype = null;         // 2.0.12.0 (2020-1-8)

            if ($scope.SubSelected) {
                if ($scope.SubSelected.FurtherCase)
                    $scope.SubSelected.FurtherCase = false;
                if ($scope.SubSelected.ClaimBenefitId)
                    $scope.SubSelected.ClaimBenefitId = null;
                if ($scope.SubSelected.ClaimNatureId)
                    $scope.SubSelected.ClaimNatureId = null;
                if ($scope.SubSelected.ClaimDesc)
                    $scope.SubSelected.ClaimDesc = null;

            }
       

            if ($scope.cvBenefitCode) {
                $scope.cvBenefitCode.sourceCollection.length = 0;
                if (typeof $scope.cvBenefitCode.refresh !== "undefined")        // 1.9.3.0 (2018-5-30)
                    $scope.cvBenefitCode.refresh();
            }

            if ($scope.cvRelatedCase) {
                $scope.cvRelatedCase.sourceCollection.length = 0;
                if (typeof $scope.cvRelatedCase.refresh !== "undefined")        // 1.9.3.0 (2018-5-30)
                    $scope.cvRelatedCase.refresh();
            }
            $scope.groupRelatedCase = [];


        };

        $scope.initData = function (scr_clm_id) {

            $scope.editItem.options = [];

            if (scr_clm_id) {
                $scope.editItem.options.push({ key: "scr_clm_id", value: scr_clm_id });
            }

            $scope.edit_form_title = null;

            //  $scope.claim.PolicyNumber = $scope.Selected.PolicyNumber;
            $scope.claim.insuredtype_id = null;

            //// combo box id
            //$scope.claim.cbInsuredId = 0;
            //$scope.claim.cbClaimantId = 0;
            //$scope.claim.cbClaimNatureBenefitId = null;
        };

        $scope.initEditFormData = function (data) {

            if (data.dgc_benefitcode)
                $scope.dgColumns_BenefitCode = data.dgc_benefitcode;

            if (data.dgc_relatedcase)
                $scope.dgColumns_RelatedCase = data.dgc_relatedcase;

            if (data.data)
                $scope.SubSelected = _service.parseDateFormat(data.data);

            if (data.lov_clm_insured)
                $scope.lov_clm_insured = data.lov_clm_insured;

            if (data.lov_clm_claimant)
                $scope.lov_clm_claimant = data.lov_clm_claimant;

            if (data.lov_clm_claimnaturebenefit)
                $scope.lov_clm_claimnaturebenefit = data.lov_clm_claimnaturebenefit;

            if (data.edit_form_title)
                $scope.edit_form_title = data.edit_form_title;

            // For Copy Mode
            if (angular.equals($scope.operMode, _enum.CRUD.Copy)) {
                // ---------------------------------------------------------------------------------------------------------
                // Insured Name
                if (($scope.SubSelected.InsuredId !== undefined) && $scope.lov_clm_insured) {
                    var x = $filter('filter')($scope.lov_clm_insured, { contact_id: $scope.SubSelected.InsuredId }, true);
                    if (x.length > 0) {
                        var rec0 = x[0];
                        $scope.claim.insuredtype_id = rec0.insuredtype_id;
                        $scope.claim.cbInsuredId = rec0.id;
                    }
                }
                //---------------------------------------------------------------------------------------------------------
                // Claimant
                if (($scope.SubSelected.ClaimantId !== undefined) && $scope.lov_clm_claimant) {
                    var y = $filter('filter')($scope.lov_clm_claimant, { contact_id: $scope.SubSelected.ClaimantId }, true);
                    if (y.length > 0) {
                        var rec1 = y[0];
                        $scope.claim.cbClaimantId = rec1.id;
                    }
                }
                // -----------------------------------------------------------------------------------------------------------
                // Claim Nature/ Claim Benefit
                if ($scope.claim.insuredtype_id &&
                    $scope.SubSelected.ClaimBenefitId &&
                    $scope.SubSelected.ClaimNatureId &&
                    $scope.lov_clm_claimnaturebenefit) {
                    var z = $filter('filter')($scope.lov_clm_claimnaturebenefit,
                                                {
                                                    claimbenefit_id: $scope.SubSelected.ClaimBenefitId,
                                                    claimnature_id: $scope.SubSelected.ClaimNatureId,
                                                    insuredtype_id: $scope.claim.insuredtype_id
                                                }, true);
                    if (z.length > 0) {
                        var rec2 = z[0];
                        $scope.claim.cbClaimNatureBenefitId = rec2.id;
                    }

                }

                $scope.onInsuredNameChanged();
                $scope.onClaimantChanged();
                $scope.onClaimNatureBenefitChanged();

            } else {
                // combo box id
                $scope.claim.cbInsuredId = 0;
                $scope.claim.cbClaimantId = 0;
                $scope.claim.cbClaimNatureBenefitId = null;

                $scope.onInsuredNameChanged();
                $scope.onClaimantChanged();
            }

        };
       
        // -----------------------------------------------------------------------------------------------------------------------
        // Insured Name Changed
        $scope.onInsuredNameChanged = function () {
            if (($scope.claim.cbInsuredId !== undefined) && $scope.lov_clm_insured) {
                var lst = $filter('filter')($scope.lov_clm_insured, { id: $scope.claim.cbInsuredId }, true);
                if (lst.length > 0) {
                    var rec = lst[0];
                    $scope.claim.insuredtype_id = rec.insuredtype_id;
                    $scope.SubSelected.InsuredId = rec.contact_id;

                }
            }
        };

        // ------------------------------------------------------------------------------------------------------------------------
        // Claimant Changed
        $scope.onClaimantChanged = function () {
            if (($scope.claim.cbClaimantId !== undefined) && $scope.lov_clm_claimant) {
                var lst = $filter('filter')($scope.lov_clm_claimant, { id: $scope.claim.cbClaimantId }, true);
                if (lst.length > 0) {
                    var rec = lst[0];
                    $scope.SubSelected.ClaimantId = rec.contact_id;
                }
            }
        };

        // -----------------------------------------------------------------------------------------------------------------------
        // Claim Nature/Claim Benefit Changed
        // 2.1.3.0 (2021-10-29)   Add IncidentDate
        $scope.onClaimNatureBenefitChanged = function () {


            // clear out old data
            $scope.cleanOldData();


            if (($scope.claim.cbClaimNatureBenefitId !== undefined) && $scope.lov_clm_claimnaturebenefit) {

                var lst = $filter('filter')($scope.lov_clm_claimnaturebenefit, { id: $scope.claim.cbClaimNatureBenefitId }, true);
                if (lst.length > 0) {
                    var rec = lst[0];

                    // Update Claim Nature and Claim Benefit
                    $scope.SubSelected.ClaimBenefitId = rec.claimbenefit_id;
                    $scope.SubSelected.ClaimNatureId = rec.claimnature_id;
                    $scope.SubSelected.ClaimDesc = rec.claim_desc;

                    // Futher Case
                    $scope.claim.isEnabledFurtherCase = rec.allow_furthercase;

                    // Has SubType
                    $scope.claim.hasSubType = rec.has_subtype;          // 2.0.12.0 (2020-1-8)

                    // 2.1.3.0 (2021-10-29)
                    // Incident Date
                    if (rec) {
                        if (typeof rec.incident_date !== 'undefined') {
                            rec.incident_date = $scope.SubSelected.IncidentDate;
                        }
                    }

                    $http({
                        url: "PolicyClaim/GetBenefitCode",
                        method: "POST",
                        data: rec,
                        headers: $scope.tokenHeader
                    })
                     .then(function (response) {
                         if (response.data) {

                             if (response.data.group) {
                                 $scope.groupRelatedCase = response.data.group;
                             }

                             if (response.data.benefitcode) {
                                 var benefitcode = _service.parseDateFormat(response.data.benefitcode);
                                 $scope.cvBenefitCode = new wijmo.collections.CollectionView(benefitcode);
                             }

                             if (response.data.relatedcase) {
                                 var relatedcase = _service.parseDateFormat(response.data.relatedcase);
                                 $scope.cvRelatedCase = new wijmo.collections.CollectionView(relatedcase);
                                 var grp_desc = new wijmo.collections.PropertyGroupDescription('ClaimGroupNumber');
                                 $scope.cvRelatedCase.groupDescriptions.push(grp_desc);
                             }

                             // 2.0.12.0 (2020-1-8)
                             if (response.data.lov_claimsubtype) {
                                 $scope.lov_claimsubtype = response.data.lov_claimsubtype
                             }


                         }
                     })
                      .finally(function () {

                      });
                }
            }
        };

        // -----------------------------------------------------------------------------------------------------------------------
        // Item Formatter Related Case
        $scope.dgItemFormatter_RelatedCase = function (panel, r, c, cell) {
            if (panel.rows[r] instanceof wijmo.grid.GroupRow && panel.cellType != wijmo.grid.CellType.RowHeader) {
                var flex = panel.grid,
                    value = flex.rows[r].dataItem.name,// get group header name
                    count = flex.rows[r].dataItem.items.length; // get items in group

                var span = (flex.rows[r].isCollapsed) ? '<span class="wj-elem-collapse wj-glyph-right"></span>' : '<span class="wj-elem-collapse wj-glyph-down-right"></span>';

                var checkbox = "";
                if ($scope.groupRelatedCase) {
                    var maxlen = $scope.groupRelatedCase.length;
                    if (maxlen > 0) {
                        var pos = -1;
                        for (var i = 0, len = maxlen; i < len; i++) {
                            if ($scope.groupRelatedCase[i].group === value) {
                                pos = i;
                                break;
                            }
                        }
                        if (pos > -1) {
                            checkbox = " <input style=\"margin-left:5px;\" type=\"checkbox\" ng-checked=\"groupRelatedCase["
                                        + pos + "].selected\" ng-click=\"onClickGroupCheckBox($event)\" value=\""
                                        + pos + "\" ></input>";
                        }
                    }
                }
                var items = _service.loadResourceString("str_items");

                cell.innerHTML = span + checkbox + " <b>" + value + "</b> (" + count + " " + items + ")";

                $compile(cell)($scope);   // link element to $scope and then ng-click will work.  
            }
        };

        $scope.onClickGroupCheckBox = function ($event) {
            if ($scope.groupRelatedCase) {
                var maxlen = $scope.groupRelatedCase.length;
                var target = $event.target;
                if (target) {
                    if (target.value !== undefined) {
                        var pos = parseInt(target.value);
                        if (pos > -1 && pos < maxlen) {
                            $scope.groupRelatedCase[pos].selected = !$scope.groupRelatedCase[pos].selected;
                            for (var i = 0; i < maxlen; i++) {
                                if (i !== pos) {
                                    $scope.groupRelatedCase[i].selected = false;

                                }
                            }
                        }
                    }
                    if (typeof $scope.cvRelatedCase.refresh !== "undefined")        // 1.9.3.0 (2018-5-30)
                        $scope.cvRelatedCase.refresh();
                }
            }

        };

        // ------------------------------------------------------------------------------------------------------------------------
        // Time Picker
        $scope.clickTimePicker = function () {
            if ($scope.dialogs.timepicker) {
                if ($scope.dialogs.timepicker.isVisible) {
                    $scope.dialogs.timepicker.hide();
                } else {
                    $scope.dialogs.timepicker.show(false);
                }
            }
        };


    }]);