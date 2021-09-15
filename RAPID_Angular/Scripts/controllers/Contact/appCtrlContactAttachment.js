app.controller('appCtrlContactAttachment', ['Upload', '$timeout', '$controller', '$scope', '$http', '$compile', '_enum', '_service',
    function (Upload, $timeout, $controller, $scope, $http, $compile, _enum, _service) {
        $controller('baseCtrlAttachment', { $scope: $scope });


        // -----------------------------------------------------------------------------------------------
        // Local Controller Scope Variables
        $scope.cvAttachment = [];
        $scope.dgAttachment = null;                      // Please declare this here, otherwise selectGridRecordByIdx() not work


        // -----------------------------------------------------------------------------------------------
        // Base Controller Scope Variables 

        $scope.parent = $scope.$parent.$parent.$parent;  // navCtrl

        $scope.dgCtrlName = "dgAttachment";              //  Refer to ctrlName of gridWrapper 

        $scope.cvItemsName = "cvAttachment";

        $scope.cxtMnu = $scope.partial_att.cxtMnu;       //  Context Menu

        $scope.editFormName = "edit_attachment";         //  Refer to Edit Form Name

        $scope.operMode = _enum.CRUD.Read;

        $scope.dgSetup = {
            height: "300px",
            selMode: "Row"
        };

        $scope.master_index_key = 'ContactId';
        $scope.index_key = 'ContactAttachmentId';

        $scope.mvcController = 'ContactAttachment';

        // Get Data
        $scope.eventGetData = "contactattachment:getdata";
        $scope.urlGetData = "ContactAttachment/GetData";

        // Add New 
        $scope.eventRequestAddNew = "contact_attachment:request_add_new";
        $scope.titleAddNew = "msg_title_Insert_ContactAttachment";
        $scope.msgAddNew = "msg_msg_Request_InsertRecord";
        $scope.urlAddNew = "ContactAttachment/AddNew";

        // Update
        $scope.urlUpdate = "ContactAttachment/Update";

        // Delete 
        $scope.eventRequestDelete = "contact_attachment:request_delete";
        $scope.titleDelete = "msg_title_Delete_ContactAttachment";
        $scope.msgDelete = "msg_msg_Request_DeleteRecord";
        $scope.urlDelete = "ContactAttachment/Delete";

        // Invalid
        $scope.titleInvalid = 'msg_title_Invalid_ContactAttachment';

        $scope.SubSelected = {};            // Seleted Item from Sub datagrid



        // ----------------------------------------------------------------------------------------------
        // Init Event Listener
        $scope.initEvtListener();



    }]);





