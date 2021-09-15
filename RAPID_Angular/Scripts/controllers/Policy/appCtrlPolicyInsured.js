
'use strict';

app.controller('appCtrlPolicyInsured', ['$filter', '$controller', '$scope', '$rootScope', '$http', '$compile', '_enum', '_service',
    function ($filter, $controller, $scope, $rootScope, $http, $compile, _enum, _service) {
    $controller('baseCtrlSubDataGrid', { $scope: $scope });

        // 1.9.4.0 (2018-5-31)  Bug fix : collectionView use "items" instead of "sourceCollection"

        $scope.cvInsured = [];
        $scope.cvModifyInsured = new wijmo.collections.CollectionView([]);      

        // Search Contact 
        $scope.SearchContact.control_name = "insured";    // No need to "SearchContact."


        $scope.dgcModifyInsured = null;

        $scope.dgSetup = {
            height: "150px",
            selMode: "Row"
        };

        // Edit Form Button. Always Enable.
        $scope.isEnabled = {
            confirm: true,
            cancel: true
        };

        $scope.parent = $scope.$parent.$parent.$parent;  // mainGrid

        $scope.dgCtrlName = "dgInsured";                    //  Refer to ctrlName of gridWrapper 
        $scope.editFormName = "edit_insured";               //  Refer to Edit Form Name
       


        $scope.operMode = _enum.CRUD.Read;

        $scope.mvcController = "PolicyInsured";
        $scope.master_index_key = "PolicyId";
        $scope.index_key = "InsuredId";

        // -------------------------------------------------------------------------------------------------------
        $scope.SubSelected = {};            // Seleted Item from Sub datagrid

        $scope.cxtMnu = $scope.partial_insured.cxtMnu;       //  Context Menu


        // -------------------------------------------------------------------------------------------------------
        $scope.pol = null;
        $scope.newInsured = null;

        // ----------------------------------------------------------------------------------------------------------------------
        // Get Data
        $scope.eventGetData = "policyinsured:getdata";
        $scope.urlGetData = "PolicyInsured/GetData";
        $scope.cvItemsName = "cvInsured";


        // Add New  (Add Insured Person) 
        $scope.eventRequestAddNew = "policyinsured:request_addnew";
        $scope.titleAddNew = "msg_title_Insert_PolicyInsured";
        $scope.msgAddNew = "msg_msg_Request_InsertRecord";

        $scope.eventAddNew = "policyinsured:addnew";
        $scope.eventAddNewSR = "policyinsured:addnew:servicerequest";
        $scope.urlAddNew = "PolicyInsured/AddInsured";


        // 2.1.3.0 (2021-4-26)
        $scope.setMsgTitleInsert = function () {
            var title = "msg_title_Insert_PolicyInsured";
            if ($scope.syscfg.insured_grpmode) {
                title = "msg_title_ModifyInsuredRecord";
            }
            return title;
        };

        $scope.setMsgMsgInsert = function () {
            var msg = "msg_msg_Request_InsertRecord";
            if ($scope.syscfg.insured_grpmode) {
                msg = "msg_msg_Request_ModifyRecord";
            }
            return msg;
        };


        // Update  (Remove Insured Person)
        $scope.eventRequestUpdate = "policyinsured:request_update";
        $scope.titleUpdate = "msg_title_Update_PolicyInsured";
        $scope.msgUpdate = "msg_msg_Request_UpdateRecord_PolicyInsured";

        $scope.eventUpdate = "policyinsured:update";
        $scope.eventUpdateSR = "policyinsured:update:servicerequest";
        $scope.urlUpdate = "PolicyInsured/RemoveInsured";


        // -----------------------------------------------------------------------------------------------
        // 2.1.3.0 (2021-4-26)
        $scope.onClickAddNew = function () {
            // Group Mode
            if ($scope.syscfg.insured_grpmode) {
                $scope.titleAddNew = $scope.setMsgTitleInsert();
                $scope.msgAddNew = $scope.setMsgMsgInsert();
            }

            $scope.$emit("messageBox:show",
            {
               clickAction1: $scope.eventRequestAddNew,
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



        // -----------------------------------------------------------------------------------------------------
        // Update (Remove Insured Person)
        $scope.onClickUpdate = function (row) {
            if (row > -1) {
                $scope.$emit("messageBox:show",
                 {
                     clickAction1: $scope.eventRequestUpdate,
                     clickOption1: null,
                     convert: true,
                     icon: 'warning',
                     title: $scope.titleUpdate,
                     content: $scope.msgUpdate,
                     button1: 'btn_Yes',
                     button2: 'btn_No',
                     style_btn1: '',
                     style_btn2: ''
                 });

            }
        };

        // Update Request Event
        if ($scope.eventRequestUpdate !== null) {
            $scope.$on($scope.eventRequestUpdate, function (s, e) {
                $scope.doRequestUpdate();
            });
        }

        // Do Request Update
        $scope.doRequestUpdate = function () {

            $scope.ddl_change($scope.Selected);  // 2.1.3.0 (2021-4-23)

            var params = {};
            params[$scope.master_index_key] = $scope.Selected[$scope.master_index_key];
            _service.ajax('GET', $scope.url.appPath, $scope.mvcController, "RemoveInsuredCfg", $scope.tokenHeader, params).then(function (data) {
                if (data) {
                    $scope.operMode = _enum.CRUD.Update;        // Remove Insured
                    $scope.dgcModifyInsured = data.dgc;

                    if ($scope.cvModifyInsured.items) {
                        _service.decryptFields(data.data);                     // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection
                        var rec = _service.parseDateFormat(data.data);         // List of Insured Person to be removed
                        $scope.cvModifyInsured = new wijmo.collections.CollectionView(rec);
                        if (typeof $scope.cvModifyInsured.refresh !== "undefined")                      // 1.9.3.0 (2018-5-30)
                            $scope.cvModifyInsured.refresh();
                    }

                    if (data.pol_ib)
                        $scope.pol = _service.parseDateFormat(data.pol_ib);

                    $scope.lov_coverage = data.lov_coverage;
                    $scope.lov_insuredtype = data.lov_insuredtype;

                    _service.showPopup($scope[$scope.editFormName]);
                    
                }
            });

        };

        // 1)  Confirm Update
        $scope.confirmUpdate = function () {
            // Invoke popup TranEffDate Dialog
            var e = [];
            e.effDate = $scope.pol.TerminationDate;
            e.event = $scope.eventUpdate;
            $scope.$emit("tranEffDtDlg:show", e);
        };


        // 2) Save Update
        $scope.update = function (e) {
            Save($scope.eventUpdateSR);
        };

        // 3) Save AddNew (Service Request)
        $scope.updateSR = function (e) {
            SaveSR($scope.urlUpdate, e);
        };


        // -----------------------------------------------------------------------------------------------------------------
        // Add (Insert Insured Person)
        $scope.doRequestAddNew = function (e) {
            // 2.1.3.0 (2021-4-26)
            if ($scope.syscfg.insured_grpmode) {
                $scope.editGroup();
            } else {
                $scope.addInsured();
            }
        };

        $scope.addInsured = function () {
            $scope.ddl_change($scope.Selected);  // 2.1.3.0 (2021-4-23)

            var params = {};
            params[$scope.master_index_key] = $scope.Selected[$scope.master_index_key];
            _service.ajax('GET', $scope.url.appPath, $scope.mvcController, "AddInsuredCfg", $scope.tokenHeader, params).then(function (data) {
                if (data) {
                    $scope.operMode = _enum.CRUD.Create;        // Add Insured
                    $scope.dgcModifyInsured = data.dgc;

                    var rec = _service.parseDateFormat(_service.decryptRecordFields(data.data));     // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection
                    $scope.newInsured = _service.clone(rec);        // clone
                    $scope.SubSelected = rec;
                    if (data.pol_ib)
                        $scope.pol = _service.parseDateFormat(data.pol_ib);
                    $scope.lov_coverage = data.lov_coverage;
                    $scope.lov_insuredtype = data.lov_insuredtype;
                    if ($scope.cvModifyInsured.items) {
                        $scope.cvModifyInsured.items.length = 0;
                        if (typeof $scope.cvModifyInsured.refresh !== "undefined")                      // 1.9.3.0 (2018-5-30)
                            $scope.cvModifyInsured.refresh();
                    }

                    _service.showPopup($scope.edit_insured);


                }
            });

        };


        

        // ---------------------------------------------------------------------------------------------------------------------------------

        // 1)  Confirm Add New
        $scope.confirmAddNew = function () {
            // Invoke popup TranEffDate Dialog
            var e = [];
            e.effDate = $scope.pol.InceptionDate;
            e.event = $scope.eventAddNew;
            $scope.$emit("tranEffDtDlg:show", e);
        };

        // 2) Save AddNew
        $scope.addNew = function (e) {
            Save($scope.eventAddNewSR);
        };

        // 3) Save AddNew (Service Request)
        $scope.addNewSR = function (e) {
            SaveSR($scope.urlAddNew, e);
        };


        // -----------------------------------------------------------------------------------------------------
        // Common Function

        // Save
        function Save(successEvent) {
            // Invoke Customer Service
            var e = {
                event: successEvent,
                servicetype: $scope.partial_insured.sr.type
            };
            $rootScope.$broadcast("policyservicerequest:request_addnew", e);
        }

        // 2.1.3.0 (2021-4-27)
        function SaveSR(urlSave, e) {
            if ($scope.syscfg.insured_grpmode) {
                $scope.doSaveGrp(e);
            } else {
                $scope.doSave(urlSave, e);
            }
        };

        // 2.1.3.0 (2021-4-27)
        $scope.doSave = function (urlSave, e) {

            // Clone Policy Record
            var pol = _service.clone($scope.Selected);


            // Update Transaction Effective Date
            if ($scope.transEffDtDlg.date) {
                pol.TransEffDate_ = $scope.transEffDtDlg.date;
            }
            pol.PaymentFrequency = $scope.pol.PaymentFrequency;
            pol.BenefitLevel = $scope.pol.BenefitLevel;
            pol.Coverage = $scope.pol.Coverage;


            // Save Data
            // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection
            var data = {
                rec1: _service.encryptRecordFieldsList($scope.cvModifyInsured.items),   
                rec2: _service.encryptRecordFields(pol),
                rec3: e
            };

            // Lock Button
            $scope.isRunning = true;

            $('html, body').css("cursor", "wait");      // 1.9.7.0 (2018-7-27)


            $http({
                method: 'POST',
                url: urlSave,
                headers: $scope.tokenHeader,
                data: data
            }).then(function (response) {

                $('html, body').css("cursor", "auto");  // 1.9.7.0 (2018-7-27)

                // 1.9.2.0 (2018-5-14) Fix Bug
                if ($scope.cvModifyInsured.items) {
                    $scope.SubSelected = $scope.cvModifyInsured.items[0];
                }
                $scope.callback_Action(response.data);      // Generic CallBack Handle
            }, function (response) {
                $('html, body').css("cursor", "auto");  // 1.9.7.0 (2018-7-27)
            });
        };
        


        // -----------------------------------------------------------------------------------------------------------------
        // Item Formatter
        $scope.dgItemFormatter = function (panel, r, c, cell) {
            // InsuredName has hyperlink.
            if (panel.cellType == wijmo.grid.CellType.Cell) {
                var col = panel.columns[c];
                if (col._binding._path == 'InsuredName') {
                    var def = $scope.partial_insured.dgc.filter(function (x) { return x.binding == 'InsuredName' });
                    if (def[0]) {
                        if (def[0].href == true) {
                            var id = $scope.cvInsured._view[r].ContactId;
                            cell.innerHTML = "<div><a ng-click='onContactClick(" + id + ")'>" + cell.innerHTML + "</a></div>";
                            $compile(cell)($scope);   // link element to $scope and then ng-click will work.   
                        }
                    }
                } else if (col._binding._path == 'TerminationDate') {
                    $(cell).addClass("grid-col-red-text");
                }
            }
        }

        // 2.1.5.0 (2021-9-2)
        $scope.onContactClick = function (id) {
            var qs = "id=" + id;
            $scope.LocHrefWithToken(qs, "Contact");
        }

        // -------------------------------------------------------------------------------------------------------------------
        // Search Contact
        $scope.onContactSelected = function (contact) {
            if (contact) {
                $scope.SubSelected.ContactId = contact.ContactId;
                $scope.SubSelected.BirthDate = contact.BirthDate;
                $scope.SubSelected.Age = contact.Age;
                $scope.SubSelected.InsuredName = contact.WholeName;
                $scope.SubSelected.IntegrationId = contact.IntegrationId;
            }
        };

        // -------------------------------------------------------------------------------------------------------------------
        // 2.1.3.0 (2021-4-26)      
        // Add Insured
        $scope.onClickAddInsured = function () {
            $scope.doCvAddInsured($scope.cvModifyInsured);
        }

        // 2.1.3.0 (2021-4-26)
        $scope.doCvAddInsured = function (cv) {
            // Insert Insured 
            var rec = $scope.SubSelected;

            // 2.1.3.0 (2021-4-26)
            cv.items.push(rec);
            if (typeof cv.refresh !== "undefined")                      // 1.9.3.0 (2018-5-30)
                cv.refresh();
            if (typeof cv.moveCurrentTo !== "undefined")                // 1.9.3.0 (2018-5-30)
                cv.moveCurrentTo(rec);

            // Load New record
            $scope.SubSelected = _service.clone($scope.newInsured);   // Clone

            // Null GrossPremium if there is no insured person added.
            if ($scope.pol)
                $scope.pol.GrossPremium = null;
        }


        // Count Record in Modify List (For Create (Add Insured) or Edit (Remove Insured)  Mode)
        $scope.countModifyRecord = function () {
            var count = 0;
            if ($scope.cvModifyInsured.items) {
                if ($scope.cvModifyInsured.items.length > 0) {
                    if (angular.equals($scope.operMode, _enum.CRUD.Create)) {
                        count = $scope.cvModifyInsured.items.length;                 // Add Insured Mode
                    } else if (angular.equals($scope.operMode, _enum.CRUD.Update)) {
                        var lst = $filter('filter')($scope.cvModifyInsured.items, { Applied: true }, true);
                        count = lst.length;                                                     // Remove Insured Moode
                    }
                }
            }
            return count;
        };

        // Remove Insured
        $scope.onClickRemoveInsured = function () {
            // 2.1.3.0 (2021-4-26)
            $scope.doCvRemoveInsured($scope.cvModifyInsured);
        }

        // 2.1.3.0 (2021-4-26)
        $scope.doCvRemoveInsured = function (cv) {
            if (cv.items) {
                var rec = cv.currentItem;
                if (rec) {
                    var i = cv.items.lastIndexOf(rec);
                    if (i > -1) {
                        cv.items.splice(i, 1);
                        if (typeof cv.refresh !== "undefined")                      // 1.9.3.0 (2018-5-30)
                            cv.refresh();
                    }
                }
            }

            // Null GrossPremium if there is no insured person added.
            if ($scope.pol)
                $scope.pol.GrossPremium = null;
        };

        // ---------------------------------------------------------------------------------------------------------------------
        // Calculate Rerate Premium
        $scope.onClickCalculate = function () {


            var bAddRemove = (angular.equals($scope.operMode, _enum.CRUD.Create));      // Add Insured: true; Remove Insured : false

            // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection
            var url = "PolicyInsured/ReCalculatePremium";
            var data = {
                rec1: _service.encryptRecordFieldsList($scope.cvModifyInsured.items),
                rec2: _service.encryptRecordFields($scope.pol),
                rec3: bAddRemove
            };
            
            $http({
                method: 'POST',
                url: url,
                headers: $scope.tokenHeader,
                data: data
            }).then(function (response) {
                var data = response.data;
                if (!data.isOK) {
                    _service.promptMessageBox(data);
                } else {
                    if (data.pol_ib)
                        $scope.pol =  _service.parseDateFormat(data.pol_ib);
                }

            }, function (response) {
            });


        };


        // --------------------------------------------------------------------------------------------------------
        // Modify Insured Datagrid

        $scope.dgItemFormatter_Modify = function (panel, r, c, cell) {
            // InsuredName has hyperlink.
            if (panel.cellType == wijmo.grid.CellType.Cell) {
                var col = panel.columns[c];
                if (col._binding._path == 'TerminationDate') {
                    $(cell).addClass("grid-col-red-text");
                }
            }
        }

        // --------------------------------------------------------------------------------------------------------
        // Set/Clean Termination Date if Applied is ticked/unticked
        $scope.cellEditEnded_Modify = function (s, e) {
            
            // 2.1.3.0 (2021-4-27)
            if ($scope.syscfg.insured_grpmode) {
                $scope.doCellEditEnded_Modify(s, e, $scope.cvRemoveInsured, $scope.dgcRemoveInsured);
            } else {
                $scope.doCellEditEnded_Modify(s, e, $scope.cvModifyInsured, $scope.dgcModifyInsured);
            }
            
        };

        // 2.1.3.0 (2021-4-27)
        $scope.doCellEditEnded_Modify = function (s,e, cv, dgc) {
            if (s && e ) {
                var row = e._rng._row;
                var col = e._rng._col;
                if (row > -1 && col > -1 && cv && dgc) {
                    var header = s._cols[col]._hdr;
                    var lst = $filter('filter')(dgc, { header: header }, true);
                    if (lst.length > 0) {
                        var rec = cv.items[row];
                        var binding = lst[0].binding;
                        if (binding == "Applied") {
                            if ($scope.pol.TerminationDate) {
                                rec.TerminationDate = (rec.Applied) ? $scope.pol.TerminationDate : null;
                                if (typeof cv.refresh !== "undefined")                      // 1.9.3.0 (2018-5-30)
                                    cv.refresh();
                                if (typeof $scope.pol.GrossPremium !== 'undefined') {
                                    $scope.pol.GrossPremium = null;                         // 2.1.3.0 (2021-4-27)
                                }
                            }
                        }
                    }
                }
            }
        };



        // -------------------------------------------------------------------------------------------------------
        // 2.0.12.0 (2020-6-11)     Bug fix
        // Cancel Button
        $scope.onClickCancel = function (s, e) {

            // Hide Contact Search Box
            $scope.hidePopupControls();

            // 1.9.2.0 (2018-5-2)   Refresh Data for All Cases
            // Refresh Data
            var params = {};
            params[$scope.master_index_key] = $scope.Selected[$scope.master_index_key];
            $scope.getData(params);

            _service.hidePopup($scope[$scope.editFormName]);
            $scope.operMode = _enum.CRUD.Read;
        };

        // ------------------------------------------------------------------------------------------------------------------------------
        // Benefit Level
        // 2.1.3.0 (2021-4-23) Handle Null Value

        //$scope.ddl_change = function (rec) {
        //  //  Customize
        //};

        // 2.1.3.0 (2021-4-28)
        $scope.onChangeBenefitLevel = function () {
            if ($scope.syscfg.chg_plan_opt == '1') {
                if ($scope.pol) {
                    if ($scope.pol.BenefitLevel == $scope.pol.BenefitLevel_Prev) {
                        $scope.updateEffDate($scope.pol.EffDate_Opt0);
                    } else {
                        $scope.updateEffDate($scope.pol.EffDate_Opt1);
                    }
                }
            }
        };

        // 2.1.3.0 (2021-4-28)
        $scope.updateEffDate = function (eff_date) {

            $scope.pol.InceptionDate = eff_date;
            $scope.pol.TerminationDate = eff_date;

            // Group Mode 
            if ($scope.isGrpMode()) {
                $scope.cvAddInsured.items.forEach(function (x) {
                    x.InceptionDate = eff_date;
                });
                if (typeof $scope.cvAddInsured.refresh !== "undefined")                      // 1.9.3.0 (2018-5-30)
                    $scope.cvAddInsured.refresh();
                $scope.cvRemoveInsured.items.forEach(function (x) {
                    if (x.Applied) {
                        x.TerminationDate = eff_date;
                    }
                });
                if (typeof $scope.cvRemoveInsured.refresh !== "undefined")                      // 1.9.3.0 (2018-5-30)
                    $scope.cvRemoveInsured.refresh();
            } else {
                $scope.cvModifyInsured.items.forEach(function (x) {
                    if ($scope.operMode == _enum.CRUD.Create) {
                        x.InceptionDate = eff_date;             // Add Insured Mode
                    } else {
                        if (x.Applied) {
                            x.TerminationDate = eff_date;       // Remove Insured Mode
                        }
                    }
                });
                if (typeof $scope.cvModifyInsured.refresh !== "undefined")                      // 1.9.3.0 (2018-5-30)
                    $scope.cvModifyInsured.refresh();
            }

        };

        // ---------------------------------------------------------------------------------------------------------------------
        // 2.1.3.0 (2021-4-26)
        // Group Insured Edit
        $scope.cvAddInsured = new wijmo.collections.CollectionView([]);
        $scope.cvRemoveInsured = new wijmo.collections.CollectionView([]);
        $scope.currTab = null;

        $scope.isGrpMode = function () {
            var is_mod = false;
            if ($scope.syscfg.insured_grpmode) {
                is_mod = $scope.syscfg.insured_grpmode;
            }
            return is_mod;
        };

        $scope.isAnniversaryDate = function () {
            var ret = false;
            if ($scope.syscfg.chg_plan_opt == '1') {
                if ($scope.pol) {
                    if (typeof $scope.pol.InceptionDate !== 'undefined' &&
                        typeof $scope.pol.EffDate_Opt1 !== 'undefined')
                    ret = ($scope.pol.InceptionDate.getTime() == $scope.pol.EffDate_Opt1.getTime());
                }
            }
            return ret;
        };

        $scope.editGroup = function () {

            $scope.editFormName = "edit_insured_grp";       //  2.1.3.0 (2021-4-26)

            $scope.ddl_change($scope.Selected);  // 2.1.3.0 (2021-4-23)

            var params = {};
            params[$scope.master_index_key] = $scope.Selected[$scope.master_index_key];
            _service.ajax('GET', $scope.url.appPath, $scope.mvcController, "GrpInsuredCfg", $scope.tokenHeader, params).then(function (data) {


                if (data) {

                    // Add Insured Person
                    $scope.dgcAddInsured = data.dgc.add;
                    _service.decryptFields(data.data.add);  // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection
                    var rec = _service.parseDateFormat(data.data.add);    
                    $scope.newInsured = _service.clone(rec);        // clone
                    $scope.SubSelected = rec;
                    if (data.pol_ib)
                        $scope.pol = _service.parseDateFormat(data.pol_ib);
                    $scope.lov_coverage = data.lov_coverage;
                    $scope.lov_insuredtype = data.lov_insuredtype;
                    if ($scope.cvAddInsured.items) {
                        $scope.cvAddInsured.items.length = 0;
                        if (typeof $scope.cvAddInsured.refresh !== "undefined")                      // 1.9.3.0 (2018-5-30)
                            $scope.cvAddInsured.refresh();
                    }

                    // Remove Insured Person
                    $scope.dgcRemoveInsured = data.dgc.rmv;

                    if ($scope.cvRemoveInsured.items) {
                        _service.decryptFields(data.data.rmv);                           // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection
                        var rec2 = _service.parseDateFormat(data.data.rmv);         // List of Insured Person to be removed
                        $scope.cvRemoveInsured = new wijmo.collections.CollectionView(rec2);
                        if (typeof $scope.cvRemoveInsured.refresh !== "undefined")                      // 1.9.3.0 (2018-5-30)
                            $scope.cvRemoveInsured.refresh();
                    }



                    _service.showPopup($scope.edit_insured_grp);

                    setTimeout(function () {
                        $scope.currTab = 'add';
                        $('#InsuredTab li:eq(0) a').tab('show');
                        if (typeof $scope.cvAddInsured.refresh !== "undefined")                      // 1.9.3.0 (2018-5-30)
                            $scope.cvAddInsured.refresh();
                        $scope.edit_insured_grp.invalidate(false);      // 2.0.11.0 (2019-12-9)
                    }, 250);


                }
            });
        };

        $scope.onClickAddInsuredTab = function () {
            $scope.currTab = 'add';
            if (typeof $scope.cvAddInsured.refresh !== "undefined") {                      // 1.9.3.0 (2018-5-30)
                $scope.cvAddInsured.refresh();
            }
        };

        $scope.onClickRemoveInsuredTab = function () {
            $scope.currTab = 'rmv';
            if (typeof $scope.cvRemoveInsured.refresh !== "undefined") {                   // 1.9.3.0 (2018-5-30)
                $scope.cvRemoveInsured.refresh();
            }
        };

        $scope.onClickAddInsuredGrp = function () {
            $scope.doCvAddInsured($scope.cvAddInsured);
        };

        $scope.onClickRemoveInsuredGrp = function () {
            $scope.doCvRemoveInsured($scope.cvAddInsured);
        };

        $scope.countAddRecordGrp = function () {
            var count = 0;
            if ($scope.cvAddInsured.items) {
                count = $scope.cvAddInsured.items.length;
            }
            return count;
        };

        $scope.countRemoveRecordGrp = function () {
            var count = 0;
            if ($scope.cvRemoveInsured.items) {
                var lst = $filter('filter')($scope.cvRemoveInsured.items, { Applied: true }, true);
                count = lst.length;
            }
            return count;
        };

        $scope.countModifyRecordGrp = function () {
            var count = $scope.countAddRecordGrp() + $scope.countRemoveRecordGrp();
            return count;
        };

        $scope.countModifyInsuredDetails = function () {
            var str = _service.loadResourceString("str_Add_Removed_Insured_Person_Count");
            return _service.stringFormat(str, $scope.countAddRecordGrp(), $scope.countRemoveRecordGrp());
        };

        $scope.onClickCalculateGrp = function () {

            var url = "PolicyInsured/GrpReCalculatePremium";
            var data = {
                rec1: _service.encryptRecordFieldsList($scope.cvAddInsured.items),
                rec2: _service.encryptRecordFieldsList($scope.cvRemoveInsured.items),
                rec3: $scope.pol
            };
            
            $http({
                method: 'POST',
                url: url,
                headers: $scope.tokenHeader,
                data: data
            }).then(function (response) {
                var data = response.data;
                if (!data.isOK) {
                    _service.promptMessageBox(data);
                } else {
                    if (data.pol_ib) {
                        $scope.pol = _service.parseDateFormat(data.pol_ib);
                    }

                }

            }, function (response) {
            });


        };

        $scope.onClickConfirmGrp = function () {
            $scope.confirmAddNew();
        };

        $scope.doSaveGrp = function (e) {

            // Clone Policy Record
            var pol = _service.clone($scope.Selected);


            // Update Transaction Effective Date
            if ($scope.transEffDtDlg.date) {
                pol.TransEffDate_ = $scope.transEffDtDlg.date;
            }
            pol.PaymentFrequency = $scope.pol.PaymentFrequency;
            pol.BenefitLevel = $scope.pol.BenefitLevel;
            pol.Coverage = $scope.pol.Coverage;

            // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection
            // Save Data
            var data = {
                rec1: _service.encryptRecordFieldsList($scope.cvAddInsured.items),
                rec2: _service.encryptRecordFieldsList($scope.cvRemoveInsured.items),
                rec3: _service.encryptRecordFields(pol),
                rec4: e
            };

            // Lock Button
            $scope.isRunning = true;

            $('html, body').css("cursor", "wait");      // 1.9.7.0 (2018-7-27)


            $http({
                method: 'POST',
                url: 'PolicyInsured/GrpModifyInsured',
                headers: $scope.tokenHeader,
                data: data
            }).then(function (response) {

                $('html, body').css("cursor", "auto");  // 1.9.7.0 (2018-7-27)

                // Check either one
                if ($scope.cvRemoveInsured.items.length > 0) {
                    $scope.SubSelected = $scope.cvRemoveInsured.items[0];
                } else if ($scope.cvAddInsured.items.length > 0) {
                    $scope.SubSelected = $scope.cvAddInsured.items[0];
                }


                $scope.callback_Action(response.data);      // Generic CallBack Handle
            }, function (response) {
                $('html, body').css("cursor", "auto");  // 1.9.7.0 (2018-7-27)
            });
        };

        // ------------------------------------------------------------------------------------------------------
        // 2.1.3.0 (2021-4-30)    
        // Disable Menu if there is pending Change Plan Case.
        $scope.menuItemFormatter = function (row) {
            var cxtMnu = _service.clone($scope.cxtMnu);
            var len = cxtMnu.length;
            for (var i = 0; i < len; i++) {
                if ($scope.Selected.PendingChangeBenefitLevel_) {
                    cxtMnu[i].isAllow = false;
                }
            }
            return _service.cxtMenuItemFormatter(cxtMnu, row);
        };



        // ------------------------------------------------------------------------------------------------------------------
        // Init Event Listener
        $scope.initEvtListener();

}]);



