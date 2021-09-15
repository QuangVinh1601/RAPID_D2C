
app.controller('appCtrlContactAddress', ['$controller', '$scope', '$rootScope', '$http', '$compile', '_enum', '_service',
    function ($controller, $scope, $rootScope, $http, $compile, _enum, _service) {
        $controller('baseCtrlSubDataGrid', { $scope: $scope });

        // -----------------------------------------------------------------------------------------------
        // Local Controller Scope Variables
        $scope.cvAddress = [];
        $scope.dgAddress = null;                      // Please declare this here, otherwise selectGridRecordByIdx() not work    

        // -------------------------------------------------------------------------------------------------------
        $scope.dgSetup = {
            height: "300px",
            selMode: "Row"
        };

        // Edit Form Button. Always Enable.
        $scope.isEnabled = {
            confirm: true,
            cancel: true
        };

        $scope.parent = $scope.$parent.$parent.$parent;  // navCtrl

        $scope.dgCtrlName = "dgAddress";              //  Refer to ctrlName of gridWrapper 
        $scope.editFormName = "edit_address";         //  Refer to Edit Form Name

        $scope.operMode = _enum.CRUD.Read;

        $scope.mvcController = "ContactAddress";
        $scope.master_index_key = "ContactId";
        $scope.index_key = "ContactAddressId";

        // -------------------------------------------------------------------------------------------------------
        $scope.SubSelected = {};            // Seleted Item from Sub datagrid

        // -------------------------------------------------------------------------------------------------------
        // Get Data 
        $scope.eventGetData = "contactaddress:getdata";
        $scope.urlGetData = "ContactAddress/GetData";
        $scope.cvItemsName = "cvAddress";          // Refer to CollectionView

        // Add New 
        $scope.eventRequestAddNew = "contactaddress:request_addnew";
        $scope.titleAddNew = "msg_title_ContactAddress_InsertRecord";
        $scope.msgAddNew = "msg_msg_Request_InsertRecord";

        $scope.eventAddNew = "contactaddress:addnew";
        $scope.eventAddNewSR = "contactaddress:addnew:servicerequest";
        $scope.urlValidateAddNew = "ContactAddress/ValidateAddNew";
        $scope.urlAddNew = "ContactAddress/AddNew";


        // Update
        $scope.eventUpdate = "contactaddress:update";
        $scope.eventUpdateSR = "contactaddress:update:servicerequest";
        $scope.urlValidateUpdate = "ContactAddress/ValidateUpdate";
        $scope.urlUpdate = "ContactAddress/Update";

        // Delete 
        $scope.eventRequestDelete = "contactaddress:request_delete";
        $scope.titleDelete = "msg_title_ContactAddress_DeleteRecord";
        $scope.msgDelete = "msg_msg_Request_DeleteRecord";

        $scope.eventDelete = "contactaddress:delete";
        $scope.eventDeleteSR = "contactaddress:delete:servicerequest";
        $scope.urlValidateDelete = "ContactAddress/ValidateDelete";
        $scope.urlDelete = "ContactAddress/Delete";

        // Detect Changed
        $scope.eventDetectChanged = "contactaddress:detectchanged";

        // Invalid
        $scope.titleInvalid = null;

        // Context Menu
        $scope.cxtMnu = $scope.partial_adr.cxtMnu;       //  Context Menu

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

        // --------------------------------------------------------------------------------------------------
        // DELETE
        // 1) RequestDelete
        $scope.requestDelete = function (e) {
            if (e > -1) {
                $scope.operMode = _enum.CRUD.Delete;
                var cv = $scope[$scope.cvItemsName];
                $scope.SubSelected = cv.items[e];                 // Push Selected Item onto EditForm
                Validate($scope.urlValidateDelete, $scope.eventDelete);
            }
        };

        // 2) Save Delete
        $scope.delete = function (e) {
            Save($scope.eventDeleteSR);
        };

        // 3) Save Delete (Service Request)
        $scope.deleteSR = function (e) {
            SaveSR($scope.urlDelete, e);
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
            var options = [];
            if ($scope.Selected.AddrModification_Num_ != undefined) {
                options.push({ key: 'addr_modification_num', value: $scope.Selected.AddrModification_Num_ });
            }
            var data = {
                rec1: _service.encryptRecordFields($scope.SubSelected),                     // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection
                rec2: {
                    items: _service.encryptRecordFieldsList($scope.cvAddress.items),        // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection
                    options: options
                }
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
                servicetype: $scope.partial_adr.sr.type,
                servicesubtype: $scope.partial_adr.sr.subtype
            };
            $rootScope.$broadcast("contactservicerequest:request_addnew", e);
        }

        function SaveSR(urlSave, e)
        {
            $('html, body').css("cursor", "wait");      // 1.9.7.0 (2018-7-27)


            // Save Data
            var data = GetQueryData();

            // Update Transaction Effective Date
            if ($scope.transEffDtDlg.date) {
                data.rec1.TransEffDate_ = $scope.transEffDtDlg.date;
            }
            // Service Request
            data.rec2['sr'] = e;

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
       


    }]);


