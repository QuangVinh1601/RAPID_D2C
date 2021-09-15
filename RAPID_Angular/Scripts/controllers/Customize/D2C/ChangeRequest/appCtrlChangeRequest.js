app.controller('appCtrlChangeRequest', ['$interval', '$filter', '$controller', '$rootScope', '$scope', '$http', '$compile', '_service', '_enum',
    function ($interval, $filter, $controller, $rootScope, $scope, $http, $compile, _service, _enum) {
        $controller('baseCtrlMainDataGrid', { $scope: $scope });

        // ------------------------------------------------------------------------------------------------------------------
        // Grid Config
        $scope.dgSetup = {
            autoHeight: {
                isEnabled: true,
                minHeight: 225,
                offHeightAdj: 55,
                offHeightAdjSM: 55,
                offsetElements: ['#navContainer', '#tabcontent']
            },
            selMode: "Row"
        };

         $interval(function () {
             $scope.$broadcast("datagrid:resize", "changerequest");          // Resize flexgrid
        }, 250);


        $scope.mvcController = "ChangeRequest"
        $scope.master_index_key = "RowID";


        $scope.showRecCreatedOnly = true;       // Default True


        $scope.isEditable = function () {
            return $scope.perm.u;
        };

        $scope.chgrqst = {
            lstbox : null
        };


        // ---------------------------------------------------------------------------------------------------------------------
        // (calling from Parent)
        $scope.moveToPageExtraParams = function (params) {
            if (params) {
                params["show_rec_created_only"] = $scope.showRecCreatedOnly;
                if ($scope.showAllRec) {
                    params["show_all_rec"] = $scope.showAllRec;
                    params["id"] = 1;
                    $scope.showAllRec = false;
                }
            }
        };

        $scope.simpleSearchExtraParams = function (params) {
            if (params) {
                $scope.showRecCreatedOnly = false;
                params["show_rec_created_only"] = $scope.showRecCreatedOnly;
            }
        };

        $scope.advSearchCountExtraParams = function (params) {
            if (params) {
                params["show_rec_created_only"] = false;
            }
        };

        $scope.advSearchShowDataExtraParams = function (params) {
            if (params) {
                $scope.showRecCreatedOnly = false;
                params["show_rec_created_only"] = $scope.showRecCreatedOnly;
            }
        };

        $scope.resetExtraParams = function (params) {
            if (params) {
                $scope.showRecCreatedOnly = false;
                params["show_rec_created_only"] = $scope.showRecCreatedOnly;
            }
        };

        // -----------------------------------------------------------------------------------------------------------------------
        // Show Record Created Only
        $scope.onShowRecCreatedOnly = function () {
            $scope.watchSelected = false;    //  Disable Watch before resuming original item
            var option = {
                formId: $scope.formId,
                show_footer: true            // Show Footer after filldata
            };
            $scope.showAllRec = true;        //  Must set to show all records
            $scope.$emit('mainform:refreshdata', option);
        };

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
                            var id = $scope.cvPaging._view[r].PolicyId;
                            cell.innerHTML = "<div><a ng-click='onPolicyClick(" + id + ")'>" + cell.innerHTML + "</a></div>";
                            $compile(cell)($scope);   // link element to $scope and then ng-click will work.   
                        }
                    }
                } else if (panel.cellType == wijmo.grid.CellType.Cell) {
                    var col = panel.columns[c];
                    if (col._binding._path == 'SubmissionStatus') {
                        var cls = $scope.statusCls($scope.cvPaging._view[r].SubmissionStatus_lk);
                        if (cls) {
                            $(cell).addClass(cls);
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
        // Click Cancel Button
        $scope.eventCancel = "change_request:cancel";

        $scope.cancel = function (e) {
            $scope.refreshData(true);
        };

        // -----------------------------------------------------------------------------------------------------------------------
        // Refresh Details Data
        $scope.refreshData = function (resume) {

            var e = {
                formId: $scope.formId
            };

            // resume original value and initial stage
            if ($scope.editItem.id > -1 && resume) {
                e.refresh = { id: $scope.editItem.id, field: $scope.master_index_key };
            }
            $scope.initStage();
            $scope.$emit('mainform:refreshdata', e);
        };

        // -----------------------------------------------------------------------------------------------------------------------
        // CallBack Action
        $scope.callback_Action = function (data) {

            if (!data.isOK) {
                _service.promptMessageBox(data);
            } else {
                $scope.refreshData(!data.isOK);
            }
   

        };

        // -----------------------------------------------------------------------------------------------------------------------
        // Click Confirm Button (Update)
        $scope.confirmUpdate = function () {

            if ($scope.Selected && typeof $scope.items.sourceCollection !== 'undefined') {

                $('html, body').css("cursor", "wait");
                var rec1 = _service.clone($scope.Selected);
                var rec2 = $scope.items.sourceCollection;

                var result_lk = $scope.overallResult_lk();
                if (result_lk) {
                    rec1.SubmissionStatus_lk = result_lk;
                }

                var input_data = { rec1: rec1, rec2: rec2 };
                $http({
                    method: 'POST',
                    url: 'ChangeRequest/Update',
                    headers: $scope.tokenHeader,
                    data: input_data
                }).then(function (response) {
                    $('html, body').css("cursor", "auto");

                    $scope.callback_Action(response.data);

                }, function (response) {
                    $('html, body').css("cursor", "auto");
                });

            }

        };

        // -------------------------------------------------------------------------------------------------------------------
        // Get Details Data
        $scope.items = null;
        //$scope.pol = null;
        $scope.selItem = null;
        $scope.getDetailsData = function (rec) {
            if (rec && $scope.chgrqst.lstbox) {
            
                $scope.getData_Clean();

                $('html, body').css("cursor", "wait");

                var spinner = $scope.createSpinner();
                var host = $scope.chgrqst.lstbox.hostElement;
                host.insertBefore(spinner, host.firstChild);

                $http({
                    url: "ChangeRequest/GetDetails",
                    method: "POST",
                    headers: $scope.tokenHeader,
                    data: {
                        id: rec.RowID,
                        policy_id: rec.PolicyId,
                        submit_date: rec.SubmitDate,
                        status_lk: rec.SubmissionStatus_lk
                    }
                })
               .then(function (response) {

                   $('html, body').css("cursor", "auto");
                   if (spinner.parentElement)
                        spinner.parentElement.removeChild(spinner);


                   var data = response.data;
                   if (data.items) {
                       $scope.items = new wijmo.collections.CollectionView(_service.parseDateFormat(data.items));
                       $scope.chgrqst.lstbox.itemsSource = $scope.items;
                       
                   }

                   //if (data.pol) {
                   //    $scope.pol = _service.parseDateFormat(data.pol);
                   //}

                //   document.getElementById("change-request-comment").focus();      // Set Focus to Comment
                   $scope.scrollBottom_ChngRqstItemDetails();
               })
               .finally(function (response) {
                   $('html, body').css("cursor", "auto");
                   if (spinner.parentElement)
                       spinner.parentElement.removeChild(spinner);
               });
               
            }
        };

        $scope.createSpinner = function () {
            var spinner = document.createElement('div');
            spinner.className = 'spinner-center';
            spinner.innerHTML = '<i class="fa fa-circle-o-notch fa-spin fa-fw" style="font-size:48px;color:lightgray"></i>';
            return spinner;
        };


        // --------------------------------------------------------------------------------------------------------------------
        // Clear Data before getData
        $scope.getData_Clean = function () {
            $scope.items = null;
            $scope.selItem = null;
            if ($scope.chgrqst.lstbox) {
                $scope.chgrqst.lstbox.itemsSource = null;
            }
        };

        // -----------------------------------------------------------------------------------------------------------------------
        // Payment Details Handle
        $scope.old_value_payment = null;
        $scope.new_value_payment = null;

        $scope.isPaymentDetails = function (sub_type_id, old_value, new_value) {

            var is_old_value_split = false;
            if (typeof old_value === 'string') {
                $scope.old_value_payment = old_value.split('|');
                is_old_value_split = ($scope.old_value_payment.length == 5);
            }
                

            var is_new_value_split = false;
            if (typeof new_value === 'string') {
                $scope.new_value_payment = new_value.split('|');
                is_new_value_split = ($scope.new_value_payment.length == 5);
            }
                

            return (sub_type_id == $scope.syscfg.sub_type_payment_id) && is_old_value_split && is_new_value_split;
        };

        $scope.get_payment_value = function (values, index) {
            var ret = null;
            if (Array.isArray(values)) {
                if (values.length > index) {
                    ret = values[index];
                }
            }
            return ret;
        };

        // -----------------------------------------------------------------------------------------------------------------------
        // HTML Format for old_value and new_value
        $scope.formatValue = function (value, sub_type_id) {
            var ret = null;
            if (value) {
                if (sub_type_id == $scope.syscfg.sub_type_addr_id) {                // Address
                    ret = $scope.formatAddress(value);
                } 
                else {
                    ret = '<p>' + value + '</p>';
                }
            }
            return ret;
        };

        //  Address 1
        //  Address 2
        //  Address 3
        //  Address 4
        //  Post Code  City  State
        $scope.formatAddress = function (value) {
            var ret = null;
            var addrs = value.split('|');
            if (addrs.length == 7) {
                ret = '<p>' + addrs[0].trim() + '</p>';
                ret += '<p>' + addrs[1].trim() + '</p>';
                ret += '<p>' + addrs[2].trim() + '</p>';
                ret += '<p>' + addrs[3].trim() + '</p>';
                ret += '<p>' + (addrs[5] + ' ' + addrs[4] + ' ' + addrs[6]).trim() + '</p>';
            } else {
                ret = '<p>' + value + '</p>';
            }
            return ret;
        };

        // ------------------------------------------------------------------------------------------------------------------------
        $scope.onClickResult = function () {
            document.getElementById("change-request-comment").focus();      // Set Focus to Comment
            $scope.enterUpdateMode();                                       // Enter Update Mode
        };

        $scope.onChangeComment = function () {
            $scope.enterUpdateMode();                                       // Enter Update Mode
        };
        
        $scope.enterUpdateMode = function () {
            if ($scope.isEditable() && angular.equals($scope.operMode, _enum.CRUD.Read)) {

                $scope.editItem.id = $scope.Selected.RowID;

                $scope.isEnabled = {
                    confirm: true,
                    cancel: true
                };
                $scope.$parent.lockScreen = true;                           // Lock Screen

                // enter Update Mode.
                $scope.operMode = _enum.CRUD.Update;
            }
        };

        // ------------------------------------------------------------------------------------------------------------------------
        $scope.totalItem = function () {
            var ret = 0;
            if ($scope.items) {
                if (typeof $scope.items.sourceCollection !== 'undefined') {
                    ret = $scope.items.sourceCollection.length;
                }
            }
            return ret;
        };

        $scope.totalReviewedItem = function () {
            var ret = 0;
            if ($scope.items) {
                if (typeof $scope.items.sourceCollection !== 'undefined') {
                    ret = $scope.items.sourceCollection.filter(function (x) {
                        return x.approve !== null;
                    }).length;
                }
            }
            return ret;
        };

        $scope.totalApproved = function () {
            var ret = 0;
            if ($scope.items) {
                if (typeof $scope.items.sourceCollection !== 'undefined') {
                    ret = $scope.items.sourceCollection.filter(function (x) {
                        return x.approve === true;
                    }).length;
                }
            }
            return ret;
        };

        $scope.totalRejected = function () {
            var ret = 0;
            if ($scope.items) {
                if (typeof $scope.items.sourceCollection !== 'undefined') {
                    ret = $scope.items.sourceCollection.filter(function (x) {
                        return x.approve === false;
                    }).length;
                }
            }
            return ret;
        };

        $scope.overallResult_lk = function () {
            var ret = null;
            if ($scope.lov_changerequeststatus) {
                var total = $scope.totalItem();
                var approved = $scope.totalApproved();
                var rejected = $scope.totalRejected();
                if ((approved + rejected == total) && (total > 0)) {
                    if (approved == total) {
                        ret = 'IDX_APPCO_CHANGE_SUBMISSION_APPROVED';
                    } else if (rejected == total) {
                        ret = 'IDX_APPCO_CHANGE_SUBMISSION_REJECTED';
                    } else {
                        ret = 'IDX_APPCO_CHANGE_SUBMISSION_PARTIAL_APPROVED';
                    }
                }
            }
            return ret;
        };

        $scope.overallResult = function () {
            var ret = null;
            var key = $scope.overallResult_lk();
            if (key) {
                var x = $filter('filter')($scope.lov_changerequeststatus, { key: key }, true);
                if (x.length > 0) {
                    ret = x[0].value;
                }
            }
            return ret;
        };

        $scope.overallResultCls = function () {
            var ret = null;
            var key = $scope.overallResult_lk();
            switch (key) {
                case 'IDX_APPCO_CHANGE_SUBMISSION_APPROVED':
                    ret = 'text-success';
                    break;
                case 'IDX_APPCO_CHANGE_SUBMISSION_REJECTED':
                    ret = 'text-danger';
                    break;
                case 'IDX_APPCO_CHANGE_SUBMISSION_PARTIAL_APPROVED':
                    ret = 'grid-col-blue-text'; // 'text-primary';
                    break;
            }
            return ret;

        };

        //$scope.isReviewedAll = function () {
        //    var total = $scope.totalItem();
        //    var approved = $scope.totalApproved();
        //    var rejected = $scope.totalRejected();
        //    return (total > 0) && (total == approved + rejected);
        //};


        // ------------------------------------------------------------------------------------------------------------------------
        $scope.onChangeItemListBox = function () {
           // document.getElementById("change-request-comment").focus();      // Set Focus to Comment
            $scope.scrollBottom_ChngRqstItemDetails();
        };

        $scope.scrollBottom_ChngRqstItemDetails = function () {
            //var d = $('#change_request_item_details');
            //d.animate({ scrollTop: d.prop('scrollHeight') }, 250);
        };

        // ------------------------------------------------------------------------------------------------------------------------
        $scope.isPending = function () {
            var ret = false;
            if ($scope.Selected) {
                ret = ($scope.Selected.SubmissionStatus_lk == 'IDX_APPCO_CHANGE_SUBMISSION_RECORD_CREATED');
            }
            return ret;
        };

        $scope.isProcessed = function () {
            var ret = false;
            if ($scope.Selected) {
                var proc_stat = [
                    'IDX_APPCO_CHANGE_SUBMISSION_APPROVED',
                    'IDX_APPCO_CHANGE_SUBMISSION_PARTIAL_APPROVED',
                    'IDX_APPCO_CHANGE_SUBMISSION_REJECTED'
                ];
                ret = (proc_stat.indexOf($scope.Selected.SubmissionStatus_lk) > -1);
            }
            return ret;
        };

        $scope.isCancelled = function () {
            var ret = false;
            if ($scope.Selected) {
                ret = ($scope.Selected.SubmissionStatus_lk == 'IDX_APPCO_CHANGE_SUBMISSION_CANCELLED');
            }
            return ret;
        };

        $scope.isOverWritten = function () {
            var ret = false;
            if ($scope.Selected) {
                ret = ($scope.Selected.SubmissionStatus_lk == 'IDX_APPCO_CHANGE_SUBMISSION_OVERWRITTEN');
            }
            return ret;
        };

        // ------------------------------------------------------------------------------------------------------------------------
        $scope.getItemsForm = function () {
            return $scope.isPending() ?  'partial_details_pendingitems' : 'partial_details_processeditems' ;
        };

        // ------------------------------------------------------------------------------------------------------------------------
        $scope.statusCls = function (lk) {
            var ret = null;
            switch (lk) {
                case "IDX_APPCO_CHANGE_SUBMISSION_RECORD_CREATED":
                    //ret = "grid-col-dark-grey-text";
                    if (!$scope.showRecCreatedOnly)
                        ret = "grid-col-indigo-text";
                    break;
                case "IDX_APPCO_CHANGE_SUBMISSION_OVERWRITTEN":
                    ret = "grid-col-magenta-text";
                    break;
                case "IDX_APPCO_CHANGE_SUBMISSION_PARTIAL_APPROVED":
                    ret = "grid-col-blue-text";
                    break;
                case "IDX_APPCO_CHANGE_SUBMISSION_APPROVED":
                    ret = "grid-col-approved-text";   // "grid-col-green-text"
                    break;
                case "IDX_APPCO_CHANGE_SUBMISSION_REJECTED":
                    ret = "grid-col-rejected-text";    // "grid-col-red-text"
                    break;
                case "IDX_APPCO_CHANGE_SUBMISSION_CANCELLED":
                    ret = "grid-col-brown-text";
                    break;
            }
            return ret;
        };

        // -----------------------------------------------------------------------------------------------------------------------
        $scope.commentsHeight = function (sub_type_id) {
            var ret = '10em';
            if (sub_type_id == $scope.syscfg.sub_type_addr_id) {                // Address
                ret = '5em';
            }
            return ret;

        };
      
        // ------------------------------------------------------------------------------------------------------------------------
        $scope.isValidate = function () {
            var ret = true;
            if ($scope.items && $scope.isPending()) {
                if (typeof $scope.items.sourceCollection !== "undefined") {
                    var rec = $scope.items.currentItem;
                    if (typeof rec.validation !== "undefined") {
                        ret = (_service.isNullOrWhitespace(rec.validation));
                    }
                }
            }
            return ret;
        };

        // ------------------------------------------------------------------------------------------------------------------------
        // Short Cut Key for selecting item from Request List Box:
        // Ctrl + Arrow Up    :   select up one record
        // Ctrl + Arrow Down  :   select down one record
        // Ctrl + Arrow Left  :   set approved for current record
        // Ctrl + Arrow Right :   set rejected for current record
        $scope.keyDownChangeRequest = function (e) {

            var isCtrlKey = e.ctrlKey || e.metaKey;

            e = e || window.event;
            var keyCode = e.keyCode || e.which,
                arrow = {
                    left: 37,
                    up: 38,
                    right: 39,
                    down: 40
                };
            if (isCtrlKey) {
                switch (keyCode) {
                    case arrow.up:
                        e.preventDefault();
                        $scope.pressCtrlArrowUp();
                        break;
                    case arrow.down:
                        e.preventDefault();
                        $scope.pressCtrlArrowDown();
                        break;
                    case arrow.left:
                        e.preventDefault();
                        $scope.pressCtrlArrowLeft();
                        break;
                    case arrow.right:
                        e.preventDefault();
                        $scope.pressCtrlArrowRight();
                        break;
                }
            }
        };

        $scope.pressCtrlArrowUp = function () {
            if ($scope.items) {
                if (typeof $scope.items.sourceCollection !== "undefined") {
                    var index = $scope.items.currentPosition;
                    if (index > 0) {
                        $scope.items.moveCurrentToPrevious();
                        $scope.items.refresh();
                    }
                }
            }
        };

        $scope.pressCtrlArrowDown = function () {
            if ($scope.items){
                if (typeof $scope.items.sourceCollection !== "undefined") {
                    var index = $scope.items.currentPosition;
                    var len = $scope.items.sourceCollection.length;
                    if (index > -1 && index < (len - 1)) {
                        $scope.items.moveCurrentToNext();
                        $scope.items.refresh();
                    }
                }
            }
        };

        $scope.pressCtrlArrowLeft = function () {
            if ($scope.items) {
                if (typeof $scope.items.sourceCollection !== "undefined"
                        && $scope.isValidate()
                        && $scope.isEditable()
                        && $scope.isPending()) {
                    var rec = $scope.items.currentItem;
                    if (typeof rec.approve !== "undefined") {
                        rec.approve = true;
                        $scope.items.refresh();
                        $scope.onClickResult();
                    }
                }
            }
        };

        $scope.pressCtrlArrowRight = function () {
            if ($scope.items) {
                if (typeof $scope.items.sourceCollection !== "undefined"
                            && $scope.isEditable()
                            && $scope.isPending()) {
                    var rec = $scope.items.currentItem;
                    if (typeof rec.approve !== "undefined") {
                        rec.approve = false;
                        $scope.items.refresh();
                        $scope.onClickResult();
                    }
                }
            }
        };

        // ------------------------------------------------------------------------------------------------------------------------
        $scope.onGoToRecord = function (id) {
            var e = {
                field: "RecID",
                parameter: id,
                display_field: _service.loadResourceString("lbl_AppcoRecID"),
                display_parameter: id,
                type: "String",
                page_num: 1
            };
            $scope.doSimpleSearch(e);       // Function from Parent Controller (navCtrl)
        };

        $scope.tooltipText = function (id) {
            return _service.stringFormat(_service.loadResourceString("tooltip_GoTo_Appco_Id"), id);
        };

        // ------------------------------------------------------------------------------------------------------------------------
        // Run Init Event Listener
        $scope.initEvtListener();

    }]);