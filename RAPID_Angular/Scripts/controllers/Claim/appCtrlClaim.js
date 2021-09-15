'use strict';

// add controller to app module
app.controller('appCtrlClaim', ['$interval', '$filter', '$controller', '$rootScope', '$scope', '$http', '$compile', '_service', '_enum',
    function ($interval, $filter, $controller, $rootScope, $scope, $http, $compile, _service, _enum) {
        $controller('baseCtrlMainDataGrid', { $scope: $scope });

        // 1.9.4.0 (2018-5-31)  Bug fix : collectionView use "items" instead of "sourceCollection"

        $scope.showButtons = true;

        $scope.dgSetup_Benef = {
            height: "100px",
            selMode: "Row"
        };
        $scope.cvBeneficiary = [];
        $scope.cvRelatedCase = [];
        $scope.clm_related_case = null;

        $scope.hip = {
            unit: null,
            calc_day: null,
            calc_amount: null
        };

        // ------------------------------------------------------------------------------------------------------
        // Grid Config
        $scope.dgSetup = {
            autoHeight: {
                isEnabled: true,
                minHeight: 225,
                offHeightAdj: 35,
                offHeightAdjSM: 35,
                offsetElements: ['#navContainer', '#tabcontent']
            },
            selMode: "Row"
        };


        $scope.eventMainGridScrollIntoView = "datagrid:scrollintoview";
        $interval(function () {
            $scope.$broadcast("datagrid:resize", "claim");                    // Resize flexgrid
            $scope.$broadcast($scope.eventMainGridScrollIntoView, "claim");   // Main Datagrid Record Scroll into view  (1.9.3.0 (2018-5-16))
        }, 250);


        $scope.mvcController = "Claim"
        $scope.master_index_key = "ClaimId";

        // -----------------------------------------------------------------------------------------------------------------------
        // CANCEL
        $scope.eventCancel = "claim:cancel";

        $scope.cancel = function (e) {
            if (angular.equals($scope.operMode, _enum.CRUD.Update)) {
                // resume original value and initial stage
                if ($scope.editItem.oldVal) {
                    $scope.SelectedDetails_Old = null;
                    //  $scope.SelectedDetails = $scope.editItem.oldVal;
                    $scope.getDetailsData($scope.Selected, true);           // 1.9.3.0 (2018-5-17)
                    $scope.hideTimePickerPopup();                           // 2.1.5.0 (2021-8-25)
                    $scope.initStage();
                }
            }
        };

        // -----------------------------------------------------------------------------------------------------------------------
        // CONFIRM
        $scope.confirmUpdate = function () {
            $scope.validate();                          // 2.0.12.0 (2020-2-5)
        };

        // 2.0.12.0 (2020-2-5)
        $scope.getUpdateData = function () {
            var options = [];
            options.push({ key: "form", value: $scope.getDetailsSubForm() });
            return {
                rec1: _service.encryptRecordFields($scope.SelectedDetails),     // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection
                rec2: options
            };
        };

        // 2.0.12.0 (2020-2-5)
        $scope.urlUpdateValidate = 'Claim/ValidateUpdate';
        $scope.validate =   function() {
            $('html, body').css("cursor", "wait");      // 1.9.7.0 (2018-7-27)
            var input_data = $scope.getUpdateData();     // 2.0.12.0 (2020-2-5)
            $http({
                method: 'POST',
                url: $scope.urlUpdateValidate,
                headers: $scope.tokenHeader,
                data:  input_data
            }).then(function (response) {
                $('html, body').css("cursor", "auto");  // 1.9.7.0 (2018-7-27)
                var data = response.data;
                if (!data.isOK) {
                    _service.promptMessageBox(data);
                } else {
                    $scope.update(input_data);          // 2.0.12.0 (2020-2-5)
                }
            }, function (response) {
                $('html, body').css("cursor", "auto");  // 1.9.7.0 (2018-7-27)
            });
        };

        // 2.0.12.0 (2020-2-5)
        $scope.urlUpdate = 'Claim/Update';
        $scope.update =  function(input_data)  {
            $('html, body').css("cursor", "wait");      // 1.9.7.0 (2018-7-27)
            $http({
                method: 'POST',
                url: $scope.urlUpdate,
                headers: $scope.tokenHeader,
                data: input_data
            }).then(function (response) {
                $('html, body').css("cursor", "auto");  // 1.9.7.0 (2018-7-27)
                $scope.callback_Action(response.data);
            }, function (response) {
                $('html, body').css("cursor", "auto");  // 1.9.7.0 (2018-7-27)
            });
        };

        // 2.0.12.0 (2020-2-5)  $scope.callback_Action
        $scope.callback_Action =  function(data) {

            $scope.hideTimePickerPopup();       // 2.1.5.0 (2021-8-25)

            if (!data.isOK) {
                _service.promptMessageBox(data);
            }

            if (angular.equals($scope.operMode, _enum.CRUD.Delete)) {
                // DELETE
                $scope.initStage();
                $scope.watchSelected = false;    //  Disable Watch before resuming original item
                $scope.$emit('mainform:refreshdata', e);

            } else {
                // UPDATE
                if (!data.isDetectChanged) {
                    // After Refresh Data, select the original record
                    var e = {
                        formId: $scope.formId,
                        refresh: { id: $scope.editItem.oldVal[$scope.master_index_key], field: $scope.master_index_key }
                    };
                    $scope.getDetailsData($scope.Selected, true);           // 2.0.12.0 (2020-2-26)
                    $scope.initStage();
                    $scope.watchSelected = false;    //  Disable Watch before resuming original item
                    $scope.$emit('mainform:refreshdata', e);

                } else {
                    // Update SelectedDetails 
                    $scope.SelectedDetails_Old = data.selectedDetails;
                    $scope.SelectedDetails = data.selectedDetails;


                    // 1.9.3.0 (2018-5-17)  Bugfix
                    // Update Selected
                    if ($scope.cvPaging) {
                        if ($scope.cvPaging.items) {
                            var index = $scope.cvPaging.items.indexOf($scope.Selected);
                            if (index > -1) {
                                $scope.Selected = data.selected;
                                $scope.cvPaging.items[index] = data.selected;
                                if (typeof $scope.cvPaging.refresh !== "undefined")        // 1.9.3.0 (2018-5-30)
                                    $scope.cvPaging.refresh();
                            }
                        }
                    }

                    $scope.isEnabled.confirm = false;
                    $scope.operMode = _enum.CRUD.Read;
                }
            }
           
        };

        // -----------------------------------------------------------------------------------------------------------------------
        // Add New 
        //     $scope.eventRequestAddNew = "policyclaim:request_addnew";
        $scope.titleAddNew = "msg_title_Insert_Claim";
        $scope.msgAddNew = "msg_msg_Confirm_Insert_Claim";

        // ------------------------------------------------------------------------------------------------------------------------
        // Copy
        //    $scope.eventRequestCopy = "policyclaim:request_copy";
        $scope.titleCopy = "msg_title_Copy_Claim";
        $scope.msgCopy = "msg_msg_Request_CopyClaim";

        // -------------------------------------------------------------------------------------------------------------------------
        // Delete
        $scope.eventRequestDelete = "policyclaim:request_delete";
        $scope.titleDelete = "msg_title_Delete_ClaimRecord";
        $scope.msgDelete = null;            // e.g. msg_msg_Request_DeleteRecord

        //-------------------------------------------------------------------------------------------------------------------------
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

        // ------------------------------------------------------------------------------------------------------------------------
        // Add 
        $scope.onClickAddNew = function () {
            $scope.$emit("messageBox:show",
           {
               clickAction1: "claiminsert:request_addnew",
               clickOption1: null,
               convert: true,
               icon: 'warning',
               title: $scope.titleAddNew,
               content: $scope.msgAddNew,
               button1: 'btn_Yes',
               button2: 'btn_No',
               style_btn1: '',
               style_btn2: ''
           });
        };

        // ------------------------------------------------------------------------------------------------------------------------
        // Copy
        $scope.onClickCopy = function (row) {
            if (row > -1) {
                var sel = $scope.cvPaging.items[row];
                var content = $scope.msgCopy + "|" + sel.ClaimNumber;

                $scope.$emit("messageBox:show",
                {
                    clickAction1: "claiminsert:request_copy",
                    clickOption1: sel,
                    convert: true,
                    icon: 'warning',
                    title: $scope.titleCopy,
                    content: content,
                    button1: 'btn_Yes',
                    button2: 'btn_No',
                    style_btn1: '',
                    style_btn2: ''
                });

            }
        };

        // -----------------------------------------------------------------------------------------------------------------------
        // Delete
        $scope.onClickDelete = function (row) {
            if (row > -1) {
                var sel = $scope.cvPaging.items[row];
                var data = {};
                var content = "";

                if (angular.equals(sel.AssessmentStatus_Key, "IDX_CLAIMASSESSMENTSTATUS_RECORDCREATED")) {
                    content = "msg_msg_Delete_ClaimRecord_Confirm" + "|" + sel.ClaimNumber;
                    data = {
                        clickAction1: $scope.eventRequestDelete,
                        clickOption1: sel,
                        convert: true,
                        icon: 'warning',
                        title: $scope.titleDelete,
                        content: content,
                        button1: 'btn_Yes',
                        button2: 'btn_No',
                        style_btn1: '',
                        style_btn2: ''
                    };

                } else {
                    content = "msg_msg_Delete_ClaimRecord_NotAllow" + "|" + sel.ClaimNumber + "|" + sel.AssessmentStatus;
                    data = {
                        convert: true,
                        icon: 'error',
                        title: $scope.titleDelete,
                        content: content,
                        button1: 'btn_Yes',
                        style_btn1: ''
                    };
                }

                $scope.$emit("messageBox:show", data);
            }

        };

        $scope.requestDelete = function (e) {

            $('html, body').css("cursor", "wait");      // 1.9.7.0 (2018-7-27)

            $scope.operMode = _enum.CRUD.Delete;

            $http({
                method: 'POST',
                url: "PolicyClaim/Delete",
                headers: $scope.tokenHeader,
                data: { policyId: e.PolicyId_, claimId: e.ClaimId }
            }).then(function (response) {
                $('html, body').css("cursor", "auto");  // 1.9.7.0 (2018-7-27)
                $scope.callback_Action(response.data);
            }, function (response) {
                $('html, body').css("cursor", "auto");  // 1.9.7.0 (2018-7-27)
            });
        };

        // ---------------------------------------------------------------------------------------------------------------------------
        // Get Details Sub Forms
        $scope.SelectedDetails = null;
        $scope.claimId_details = null;          // 1.9.2.0 (2018-4-26)
        $scope.getDetailsData = function (rec, bForceToGet) {

            if (rec) {
                //  Prevent from get Details Data double time
                if (($scope.claimId_details != rec.ClaimId) || bForceToGet) {       // 1.9.3.0 (2018-5-17)  Bugfix
                    
                    $scope.getDetailsData_Customize(rec, bForceToGet);  // 2.0.12.0 (2020-1-17)

                    // Save Current ClaimId
                    $scope.claimId_details = rec.ClaimId;       // 1.9.2.0 (2018-4-26)

                    $scope.SelectedDetails = null;
                    $scope.clm_related_case = null;
                    $scope.cvBeneficiary = [];
                    $scope.cvRelatedCase = [];

                    // HIP
                    $scope.hip.unit = null;
                    $scope.hip.calc_day = null;
                    $scope.hip.calc_amount = null;

                    var params = { claimId: rec.ClaimId };

                    $http({
                        url: "Claim/GetDetails",
                        method: "POST",
                        data: params,
                        headers: $scope.tokenHeader
                    })
                    .then(function (response) {
                        var data = response.data;
                        if (data) {
                            if (data.details) {
                                $scope.SelectedDetails = _service.parseDateFormat(_service.decryptRecordFields(data.details));  // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection
                            }
                            if (data.benef) {
                                $scope.cvBeneficiary = new wijmo.collections.CollectionView(_service.parseDateFormat(data.benef));
                            }
                            if (data.clm_related_case) {
                                $scope.clm_related_case = data.clm_related_case;
                            }
                            if (data.related_case) {
                                $scope.cvRelatedCase = _service.parseDateFormat(data.related_case);
                            }

                            $scope.hip_expression();

                            $scope.callback_getDetailsData_Customize();     // 1.9.2.0 (2018-4-26)
                        }
                    })
                    .finally(function () {
                        $scope.isMainGridScrollIntoView = true;
                    });

                }
            }
        };

       

        // -------------------------------------------------------------------------------------------------------------------------
        // 2.0.12.0 (2020-1-17)
        $scope.getDetailsData_Customize = function (rec, bForceToGet) {
            // This should be overriden by devired controller.
        };

        // -------------------------------------------------------------------------------------------------------------------------
        // 1.9.2.0 (2018-4-26)
        $scope.callback_getDetailsData_Customize = function () {
            // This should be overriden by devired controller.
        };


        // --------------------------------------------------------------------------------------------------------------------------
        // Selected Details Changed
        $scope.SelectedDetails_Old = null;
        $scope.$watchCollection('SelectedDetails', function (newVal, oldVal, scope) {
            if ($scope.perm.u === true) {
                
                // -----------------------------------------------------------------------------------------------------------------
                // Compare Old Value and New Value
                if (newVal && $scope.SelectedDetails_Old) {
                    if (angular.equals(newVal.ClaimId, $scope.SelectedDetails_Old.ClaimId)) {
                        if (!angular.equals(newVal, $scope.SelectedDetails_Old)) {

                            // -----------------------------------------------------
                            if (angular.equals($scope.operMode, _enum.CRUD.Read)) {
                                $scope.editItem.oldVal = oldVal;                            // capture original item before entering Edit mode
                                $scope.isEnabled = {
                                    confirm: true,
                                    cancel: true
                                };
                                $scope.$parent.lockScreen = true;                                   // Lock Screen
                            }

                            // If not at Create Mode, enter Update Mode.
                            $scope.operMode = _enum.CRUD.Update;

                            // -----------------------------------------------------------------------------------------------------
                            // Check whenever need to calculate HIP
                            $scope.check_hip_calculation(newVal, $scope.SelectedDetails_Old);

                        }
                    }
                }

                // -----------------------------------------------------------------------------------------------------------------
                // Save Old Value
                $scope.SelectedDetails_Old = _service.clone(newVal);   // Clone

            }
        });

        $scope.check_hip_calculation = function (newVal, oldVal) {
            var form = $scope.getDetailsSubForm();
            if (form == "partial_details_hip_forms" || form == "partial_details_dib_forms") {
                
                // ---------------------------------------------------------------------------------
                // Hospitalized Dates
                if (!angular.equals(newVal.HospitalizedStartDate, oldVal.HospitalizedStartDate) ||
                    !angular.equals(newVal.HospitalizedEndDate, oldVal.HospitalizedEndDate) ||
                    !angular.equals(newVal.HospitalizedStartDate_Double, oldVal.HospitalizedStartDate_Double) ||
                    !angular.equals(newVal.HospitalizedEndDate_Double, oldVal.HospitalizedEndDate_Double)) {
                    $scope.hip_calculation();
                }
               
            }
        };

        // -------------------------------------------------------------------------------------------------------------------------
        // Build Up Hospital Income Expression Text in Screen
        $scope.hip_expression = function () {
            var form = $scope.getDetailsSubForm();
            if (form == "partial_details_hip_forms" || form == "partial_details_dib_forms") {
                if ($scope.SelectedDetails) {
                    // Benefit Unit
                    $scope.hip.unit = $scope.SelectedDetails.Unit_Benefit;
                    // Days
                    var day = (!$scope.SelectedDetails.DoubleHospitalization) ? $scope.SelectedDetails.CalcDay
                                    : ($scope.SelectedDetails.CalcDay + $scope.SelectedDetails.CalcDay_Double);
                    $scope.hip.calc_day = (!$scope.SelectedDetails.DoubleHospitalization) ? $scope.SelectedDetails.CalcDay
                                    : "( " + $scope.SelectedDetails.CalcDay + " + " + $scope.SelectedDetails.CalcDay_Double + " )";
                    // Amount
                    $scope.hip.calc_amount = $scope.hip.unit * day;
                }
            }
        };

        // ------------------------------------------------------------------------------------------------------------------------
        // For HIP and DIB,  Change Hospitialize Dates and Double Income/ICU check box
        $scope.hip_calculation = function () {
            if ($scope.SelectedDetails) {
                var params = {
                    rec1: _service.encryptRecordFields($scope.SelectedDetails),     // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection
                    rec2: null
                };
                $http({
                    url: "Claim/CalculateHIP",
                    method: "POST",
                    data: params,
                    headers: $scope.tokenHeader
                })
                .then(function (response) {
                    var data = response.data;
                    if (data) {
                        if (data.isOK) {
                            SelectedChangeValues(data);
                            $scope.hip_expression();
                        } else {
                            _service.promptMessageBox(data);        // Error
                        }
                    }
                })
                .finally(function () {
                });
            }
        };

        function SelectedChangeValues(changed) {
            var keys = Object.keys(changed);
            var length = keys.length;
            for (var i = 0; i < length; i++) {
                var name = keys[i];
                $scope.SelectedDetails[name] = changed[name];
            }
        };

        // -------------------------------------------------------------------------------------------------------------------------
        // Double Hospitialization Check Box
        $scope.onDoubleHospitalizationChanged = function () {
            if ($scope.SelectedDetails.DoubleHospitalization) {
                $scope.SelectedDetails.HospitalizedStartDate_Double = $scope.SelectedDetails.HospitalizedStartDate;
                $scope.SelectedDetails.HospitalizedEndDate_Double = $scope.SelectedDetails.HospitalizedEndDate;
            } else {
                $scope.SelectedDetails.HospitalizedStartDate_Double = null;
                $scope.SelectedDetails.HospitalizedEndDate_Double = null;
            }
        };

        // -------------------------------------------------------------------------------------------------------------------------
        // Triple HIP Income with ICU for SLM, D2C, STMB
        $scope.isICU = function () {
            var ret = false;
            if ($scope.Selected) {
                ret = ($scope.Selected.IsDouble_ && $scope.Selected.ClaimAmountPercent_ == 300.0);
            }
            return ret;
        };

        // ------------------------------------------------------------------------------------------------------------------------
        // For Death, Change Percent and re-calculate TotalClaimAmount 
        $scope.onAmountPercentChanged = function () {
            if ($scope.SelectedDetails) {
                $scope.SelectedDetails.TotalClaimsAmount = +($scope.SelectedDetails.AmountPayable * $scope.SelectedDetails.ClaimAmountPercent / 100.0).toFixed(2);
            }
        };

        // -------------------------------------------------------------------------------------------------------------------------
        // Sub Form Type
        $scope.getDetailsSubForm = function () {
            var form = "partial_details_empty";             // Show Blank SubForms if not subform found
            var count = 0
            if ($scope.cvPaging) {
                if ($scope.cvPaging.items)
                       count = $scope.cvPaging.items.length;
            }
            if ($scope.Selected && $scope.lov_claim_form_mapping && count > 0) {
                var lst = $filter('filter')($scope.lov_claim_form_mapping, {
                    claimbenefit_key: $scope.Selected.ClaimBenefit_LookupKey,
                    claimnature_key: $scope.Selected.CliamNature_LookupKey
                }, true);
                if (lst.length > 0)
                    form = lst[0].form;
            }
            return form;
        };

        //$scope.$on('$includeContentLoaded', function (event, templateName) {
        //    //console.log(templateName);
        //});

        // -------------------------------------------------------------------------------------------------------------------------
        // 1.9.3.0 (2018-5-21)
        $scope.$on("claim:tab_details", function (s, e) {
            // Reflect datagrid
            if ($scope.cvBeneficiary) {
                if (typeof $scope.cvBeneficiary.refresh !== "undefined")        // 1.9.3.0 (2018-5-30)
                    $scope.cvBeneficiary.refresh();
            }
        });


        // ------------------------------------------------------------------------------------------------------------------------
        // ItemFormatter
        $scope.dgItemFormatter = function (panel, r, c, cell) {
            // PolicyNuber has hyperlink.
            if (panel.cellType == wijmo.grid.CellType.Cell) {
                var col = panel.columns[c];
                if (col._binding._path == 'PolicyNumber') {
                    var def = $scope.dgColumns.filter(function (x) { return x.binding == 'PolicyNumber' });
                    if (def[0]) {
                        if (def[0].href == true) {
                            var id = $scope.cvPaging._view[r].PolicyId_;
                            cell.innerHTML = "<div><a ng-click='onPolicyClick(" + id + ")'>" + cell.innerHTML + "</a></div>";
                            $compile(cell)($scope);   // link element to $scope and then ng-click will work.   
                        }
                    }
                }
            }
        };

        // 2.1.5.0 (2021-9-2)
        $scope.onPolicyClick = function (id) {
            var qs = "id=" + id;
            $scope.LocHrefWithToken(qs, "Policy");
        };

        // ------------------------------------------------------------------------------------------------------------------------
        // Item Formatter (Beneficiary)
        $scope.dgItemFormatter_Benef = function (panel, r, c, cell) {
            if (panel.cellType == wijmo.grid.CellType.Cell) {
                var col = panel.columns[c];
                if (col._binding._path == 'BeneficiaryName') {
                    var def = $scope.dgc_benef.filter(function (x) { return x.binding == 'BeneficiaryName' });
                    if (def[0]) {
                        if (def[0].href == true) {
                            var id = $scope.cvBeneficiary._view[r].ContactId;
                            cell.innerHTML = "<div><a ng-click='onContactClick(" + id + ")'>" + cell.innerHTML + "</a></div>";
                            $compile(cell)($scope);   // link element to $scope and then ng-click will work.   
                        }
                    }
                }
            }
        };

        // 2.1.5.0 (2021-9-2)
        $scope.onContactClick = function (id) {
            var qs = "id=" + id;
            $scope.LocHrefWithToken(qs, "Contact");
        };


        // ------------------------------------------------------------------------------------------------------------------------
        // Tab Change Item
        $scope.onClickTab = function (id) {
            if ($scope.operMode === _enum.CRUD.Read) {
                // Save current selected Tab
                $scope.selTabId = id;
                // Load Data for related Pane
                $scope.selTabGetData(id, $scope.Selected);
                // Trigger to Scroll Selected Row in Main Datagrid View     (1.9.3.0 (2018-5-16))
                $scope.isMainGridScrollIntoView = true;
            }
        };

        // ------------------------------------------------------------------------------------------------------------------------
        // Time Picker
        $scope.clickTimePicker = function ($event, model) {
            // Button's Value has control name of timepicker popup
            var target = $event.currentTarget;
            if (target) {
                if (target.value) {
                    var control = $scope.dialogs[target.value];
                    
                    if (control) {
                        if (model) {
                            if (control.isVisible) {
                                control.hide();
                            } else {
                                control.show(false);
                            }
                        } else {
                            control.hide();             // If model value is null, not allow to popup timepicker
                        }
                    }
                }
            }
        };

        // ------------------------------------------------------------------------------------------------------------------------
        // Tree View Format Item
        $scope.tvFormatItem = function (s, e) {
            if (e.level == 0 && $scope.clm_related_case) {
                var claim_number = e.dataItem.header;
                var lst = $filter('filter')($scope.clm_related_case, { ClaimNumber: claim_number }, true);
                if (lst.length > 0) {
                    var id = lst[0].ClaimId;
                    e.element.innerHTML = "<a style=\"margin-left:5px;text-decoration: underline;\" ng-click='onClaimClick(" + id + ")'>" + e.element.innerHTML + "</a>";
                    $compile(e.element)($scope);   // link element to $scope and then ng-click will work.   
                }
            };
        };

        // 2.1.5.0 (2021-9-2)
        $scope.onClaimClick = function (id) {
            var qs = "id=" + id;
            $scope.LocHrefWithToken(qs, "Claim");
         
        };

      
        // --------------------------------------------------------------------------------------------------
        // 1.9.2.0 (2018-4-26)
        $rootScope.$on("claim:clear_details_id", function (s, e) {
            $scope.claimId_details = null;
        });

        // ------------------------------------------------------------------------------------------------------------------------
        // 2.0.12.0 (2020-2-25)
        $scope.lossFormDummyHeight = function () {
            return 100;
        };
      
        // ------------------------------------------------------------------------------------------------------------------------
        // 2.1.5.0 (2021-8-25)
        $scope.hideTimePickerPopup = function () {
            if ($scope.dialogs) {
                var lst = Object.keys($scope.dialogs).filter(function (x) {
                    return x.indexOf('timepicker') > -1;
                });
                lst.forEach(function (x) {
                    if (x) {
                        var wj = $scope.dialogs[x];
                        if (wj) {
                            if (typeof wj.isVisible !== 'undefined' && typeof wj.hide !== 'undefined') {
                                if (wj.isVisible) {
                                    wj.hide();
                                }
                            }
                        }
                    }
                });
            }
        };

        // ------------------------------------------------------------------------------------------------------------------------
        // Run Init Event Listener
        $scope.initEvtListener();

      


    }]);

