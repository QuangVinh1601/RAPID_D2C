

app.controller('appCtrlPolicyEPayment', ['$controller', '$scope', '$rootScope', '$http', '$compile', '_enum', '_service',
    function ($controller, $scope, $rootScope, $http, $compile, _enum, _service) {
        $controller('baseCtrlSubDataGrid', { $scope: $scope });

        $scope.cv_epay = [];
        $scope.dg_epay = null;                      // Please declare this here, otherwise selectGridRecordByIdx() not work    

        $scope.dgSetup = {
            height: "300px",
            selMode: "Row"
        };

        // Search Contact 
        $scope.SearchContact.control_name = "epayment";    // No need to "SearchContact."

        // Edit Form Button. Always Enable.
        $scope.isEnabled = {
            confirm: true,
            cancel: true
        };

        $scope.parent = $scope.$parent.$parent.$parent;     // navCtrl

        $scope.dgCtrlName = "dg_epay";                      //  Refer to ctrlName of gridWrapper 
        $scope.editFormName = "edit_epayment";              //  Refer to Edit Form Name

        $scope.operMode = _enum.CRUD.Read;

        $scope.eventGetData = "policy_epayment:getdata";
        $scope.urlGetData = "PolicyEPayment/GetData";
        $scope.cvItemsName = "cv_epay";

        $scope.master_index_key = "PolicyId";
        $scope.index_key = "PolicyAltAccountId";

        $scope.mvcController = "PolicyEPayment";

        // -------------------------------------------------------------------------------------------------------
        $scope.SubSelected = {};            // Seleted Item from Sub datagrid

        // Add New 
        $scope.eventRequestAddNew = "policy_epayment:request_addnew";
        $scope.titleAddNew = "msg_title_Insert_ePaymentAccount";
        $scope.msgAddNew = "msg_msg_Request_InsertRecord";

        $scope.eventAddNew = "policy_epayment:addnew";
        $scope.eventAddNewSR = "policy_epayment:addnew:servicerequest";
        $scope.urlValidateAddNew = "PolicyEPayment/ValidateAddNew";
        $scope.urlAddNew = "PolicyEPayment/AddNew";


        // Update
        $scope.eventUpdate = "policy_epayment:update";
        $scope.eventUpdateSR = "policy_epayment:update:servicerequest";
        $scope.urlValidateUpdate = "PolicyEPayment/ValidateUpdate";
        $scope.urlUpdate = "PolicyEPayment/Update";

      

        // Detect Changed
        $scope.eventDetectChanged = "policy_epayment:detectchanged";

        // Invalid
        $scope.titleInvalid = null;

        // Context Menu
        $scope.cxtMnu = $scope.partial_epay.cxtMnu;       //  Context Menu



        // ----------------------------------------------------------------------------------------------
        // Init Event Listener
        $scope.initEvtListener();

      

        // --------------------------------------------------------------------------------------------------
        // ADD NEW
        // 1) ConfirmAddNew 
        $scope.confirmAddNew = function () {
            Validate($scope.urlValidateAddNew, $scope.eventAddNew);
        }
      
        // 2) Save AddNew
        $scope.addNew = function (e) {
            Save($scope.eventAddNewSR);
        };

        // 3) Save AddNew (Service Request)
        $scope.addNewSR = function (e) {
            SaveSR($scope.urlAddNew, e);
        };


        // --------------------------------------------------------------------------------------------------
        // UPDATE
        // 1) ConfirmUpdate
        $scope.confirmUpdate = function () {
            Validate($scope.urlValidateUpdate, $scope.eventUpdate);
        }

        // 2)  Save Update
        $scope.update = function (e) {
            Save($scope.eventUpdateSR);
        };

        // 3) Save Update (Service Request)
        $scope.updateSR = function (e) {
            SaveSR($scope.urlUpdate, e);
        };
        
        // ---------------------------------------------------------------------------------------------------------
        // Common Private fuction

        // Validate
        function Validate(urlValidate, successEvent) {

            $('html, body').css("cursor", "wait");      // 1.9.7.0 (2018-7-27)

            $http({
                method: 'POST',
                url: urlValidate,
                headers: $scope.tokenHeader,
                data: GetQueryData()
            }).then(function (response) {
                $('html, body').css("cursor", "auto");  // 1.9.7.0 (2018-7-27)
                CallBack_Validate(response.data, successEvent);
            }, function (response) {
                $('html, body').css("cursor", "auto");  // 1.9.7.0 (2018-7-27)
            });
        }

        function GetQueryData() {
           
            var data = {
                rec1: $scope.SubSelected,
                rec2: $scope.cv_epay.items,
                rec3: null
            };
            return data;
        }

        function CallBack_Validate(data, successEvent) {
            if (!data.isOK) {

                // Detect Changed Case
                if (data.main !== undefined && data.child !== undefined) {

                    // Disable Confirm Button
                    $scope.isEnabled.confirm = false;

                    // insert DetectChanged Event form MessageBox
                    data.clickAction1 = $scope.eventDetectChanged;
                    data.clickOption1 = { main: data.main, child: data.child };
                }


                // Prompt Message Box
                _service.promptMessageBox(data);
            } else {
                // Close Edit Form
                _service.hidePopup($scope[$scope.editFormName]);

                // Invoke popup TranEffDate Dialog
                var e = [];
                e.event = successEvent;
                $scope.$emit("tranEffDtDlg:show", e);
            }
        }

        // Save
        function Save(successEvent)
        {
            // Invoke Customer Service
            var e = {
                event: successEvent,
                servicetype: $scope.partial_epay.sr.type,
                servicesubtype: $scope.partial_epay.sr.subtype
            };
            $rootScope.$broadcast("policyservicerequest:request_addnew", e);
        }

        function SaveSR(urlSave, e)
        {
            // Save Data
            var data = GetQueryData();

            // Update Transaction Effective Date
            if ($scope.transEffDtDlg.date) {
                data.rec1.C_TransEffDate = $scope.transEffDtDlg.date;
            }
            // Service Request
            data.rec3 = e;

            $('html, body').css("cursor", "wait");      // 1.9.7.0 (2018-7-27)

            $http({
                method: 'POST',
                url: urlSave,
                headers: $scope.tokenHeader,
                data: data
            }).then(function (response) {
                $('html, body').css("cursor", "auto");  // 1.9.7.0 (2018-7-27)
                $scope.callback_Action(response.data);      // Generic CallBack Handle
            }, function (response) {
                $('html, body').css("cursor", "auto");  // 1.9.7.0 (2018-7-27)
            });
        }

        // -------------------------------------------------------------------------------------------------------
        // ItemFormatter
        // Use "ItemFormatter"  better than by CellTemplate
        $scope.dgItemFormatter = function (panel, r, c, cell) {
            // InsuredName has hyperlink.
            if (panel.cellType === wijmo.grid.CellType.Cell) {
                var col = panel.columns[c];
                if (col._binding._path === 'AccountHolder') {
                    var def = $scope.partial_epay.dgc.filter(function (x) { return x.binding === 'AccountHolder' });
                    if (def[0]) {
                        if (def[0].href === true) {
                            var id = $scope.cv_epay._view[r].ContactId;
                            cell.innerHTML = "<div><a ng-click='onContactClick(" + id + ")'>" + cell.innerHTML + "</a></div>";
                            $compile(cell)($scope);   // link element to $scope and then ng-click will work.   
                        }
                    }
                } 
            }
        }

        // 2.1.5.0 (2021-9-2)
        $scope.onContactClick = function (id) {
            var qs = "id=" + id;
            $scope.LocHrefWithToken(qs, "Contact");
        }

        // ---------------------------------------------------------------------------------------------
        // Search Contact
        $scope.onContactSelected = function (contact) {
            if (contact) {

                $scope.SubSelected.ContactId = contact.ContactId;
                $scope.SubSelected.AccountHolder = contact.WholeName;
                $scope.SubSelected.AccountHolderId = contact.IntegrationId;
                $scope.SubSelected.Address1 = contact.Address1;
                $scope.SubSelected.Address2 = contact.Address2;
                $scope.SubSelected.Address3 = contact.Address3;
                $scope.SubSelected.Address4 = contact.Address4;
                $scope.SubSelected.PostCode = contact.PostCode;
                $scope.SubSelected.State = contact.State;
                $scope.SubSelected.Country = contact.Country;
                $scope.SubSelected.EmailAddress = contact.EmailAddress;
                $scope.SubSelected.CellPhoneNo = contact.CellPhoneNo;
                $scope.SubSelected.WorkPhoneNo = contact.WorkPhoneNo;
                $scope.SubSelected.HomePhoneNo = contact.HomePhoneNo;

                // Remind if Address is empty for selected Contact
                if (_service.isNullOrWhitespace(contact.Address1) &&
                    _service.isNullOrWhitespace(contact.Address2) &&
                    _service.isNullOrWhitespace(contact.Address3) &&
                    _service.isNullOrWhitespace(contact.Address4)) {
                    var content = 'msg_msg_Contact_AddressBlank|' + contact.WholeName + '|' + contact.ContactId;
                    var data = {
                        convert: true,
                        icon: 'info',
                        title: 'msg_title_Insert_ePaymentAccount',
                        content: content,
                        button1: 'btn_OK'
                    };
                    _service.promptMessageBox(data);
                }
              
            }
        };

    }]);
