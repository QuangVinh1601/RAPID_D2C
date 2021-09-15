app.controller('appCtrlProductQuestions', ['$controller', '$scope', '$rootScope', '$http', '$compile', '_enum', '_service',
    function ($controller, $scope, $rootScope, $http, $compile, _enum, _service) {
        $controller('baseCtrlSubDataGrid', { $scope: $scope });

        $scope.dgSetup = {
            height: "150px",
            selMode: "Row"
        };


        $scope.operMode = _enum.CRUD.Read;

        $scope.mvcController = "ProductQuestions";
        $scope.dgCtrlName = "dgQuestions";                     //  Refer to ctrlName of gridWrapper 
        $scope.editFormName = "edit_questions";                //  Refer to Edit Form Name


        $scope.parent = $scope.$parent.$parent.$parent;                 // navCtrl



        // -------------------------------------------------------------------------------------------------------
        $scope.SubSelected = {};            // Seleted Item from Sub datagrid


        // Context Menu
        $scope.cxtMnu = $scope.partial_questions.cxtMnu;       //  Context Menu



        $scope.master_index_key = "CampaignId";
        $scope.index_key = "CampaignQuestionId";

        // ----------------------------------------------------------------------------------------------------------------------
        // Get Data
        $scope.eventGetData = "productquestions:getdata";
        $scope.urlGetData = "ProductQuestions/GetData";
        $scope.cvItemsName = "cvQuestions";

        // Add New 
        $scope.eventRequestAddNew = "productquestions:request_addnew";
        $scope.titleAddNew = "msg_title_Insert_Question";
        $scope.msgAddNew = "msg_msg_Request_InsertRecord";
        $scope.urlValidateAddNew = "ProductQuestions/ValidateAddNew";
        $scope.urlAddNew = "ProductQuestions/AddNew";


        // Update
        $scope.urlValidateUpdate = "ProductQuestions/ValidateUpdate";
        $scope.urlUpdate = "ProductQuestions/Update";

        // Delete 
        $scope.eventRequestDelete = "productquestions:request_delete";
        $scope.titleDelete = "msg_title_Delete_Question";
        $scope.msgDelete = "msg_msg_Request_DeleteRecord";

        $scope.urlDelete = "ProductQuestions/Delete";

        // ----------------------------------------------------------------------------------------------------------------------
        // Clean Data
        $scope.$on("productquestions:cleandata", function (s, e) {
            $scope.getData_Clean();
        });


        // ----------------------------------------------------------------------------------------------------------------------
        // Add New
        $scope.doRequestAddNew = function (e) {
            // Load New Record with default value
            var params = { campaignId: $scope.selCampaign.CampaignId };
            _service.ajax('GET', $scope.url.appPath, $scope.mvcController, "NewRecord", $scope.tokenHeader, params).then(function (data) {
                if (data) {
                    $scope.operMode = _enum.CRUD.Create;
                    var rec = _service.parseDateFormat(_service.decryptRecordFields(data));    // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection
                    $scope.SubSelected = rec;
                    _service.showPopup($scope[$scope.editFormName]);

                }
            });
        };

        $scope.confirmAddNew = function () {
            Validate($scope.urlValidateAddNew, $scope.urlAddNew);
        }


        // ----------------------------------------------------------------------------------------------------------
        // Update
        $scope.confirmUpdate = function () {
            Validate($scope.urlValidateUpdate, $scope.urlUpdate);
        }

        // --------------------------------------------------------------------------------------------------
        // Delete
        $scope.requestDelete = function (e) {
            if (e > -1) {
                $scope.operMode = _enum.CRUD.Delete;
                var cv = $scope[$scope.cvItemsName];
                $scope.SubSelected = cv.items[e];                 // Push Selected Item onto EditForm
                Save($scope.urlDelete);
            }
        };


        // ---------------------------------------------------------------------------------------------------------
        // Common Private fuction

        // Validate
        function Validate(urlValidate, urlSave) {

            $('html, body').css("cursor", "wait");      // 1.9.7.0 (2018-7-27)

            var data = {
                rec1: _service.encryptRecordFields($scope.SubSelected),     // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection
                rec2: null
            };

            $http({
                method: 'POST',
                url: urlValidate,
                headers: $scope.tokenHeader,
                data: data         // 
            }).then(function (response) {
                $('html, body').css("cursor", "auto");  // 1.9.7.0 (2018-7-27)
                var data = response.data;
                if (!data.isOK) {
                    _service.promptMessageBox(data);
                } else {
                    Save(urlSave);
                }
            }, function (response) {
                $('html, body').css("cursor", "auto");  // 1.9.7.0 (2018-7-27)
            });
        }

        // Save
        function Save(urlSave) {

            $('html, body').css("cursor", "wait");      // 1.9.7.0 (2018-7-27)

            var data = {
                rec1: _service.encryptRecordFields($scope.SubSelected),     // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection
                rec2: null
            };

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



        // ----------------------------------------------------------------------------------------------------------------------
        // Init Event Listener
        $scope.initEvtListener();

    }]);
