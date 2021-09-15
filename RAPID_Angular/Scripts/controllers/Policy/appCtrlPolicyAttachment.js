app.controller('appCtrlPolicyAttachment', ['Upload', '$timeout', '$controller', '$scope', '$http', '$compile', '_enum', '_service',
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

        $scope.master_index_key = 'PolicyId';
        $scope.index_key = 'PolicyAttachmentId';

        $scope.mvcController = 'PolicyAttachment';

        // Get Data
        $scope.eventGetData = "policyattachment:getdata";
        $scope.urlGetData = "PolicyAttachment/GetData";

        // Add New 
        $scope.eventRequestAddNew = "policy_attachment:request_add_new";
        $scope.titleAddNew = "msg_title_Insert_PolicyAttachment";
        $scope.msgAddNew = "msg_msg_Request_InsertRecord";
        $scope.urlAddNew = "PolicyAttachment/AddNew";

        // Update
        $scope.urlUpdate = "PolicyAttachment/Update";

        // Delete 
        $scope.eventRequestDelete = "policy_attachment:request_delete";
        $scope.titleDelete = "msg_title_Delete_PolicyAttachment";
        $scope.msgDelete = "msg_msg_Request_DeleteRecord";
        $scope.urlDelete = "PolicyAttachment/Delete";

        // Invalid
        $scope.titleInvalid = 'msg_title_Invalid_PolicyAttachment';

        $scope.SubSelected = {};            // Seleted Item from Sub datagrid

       

       

        // ----------------------------------------------------------------------------------------------
        // Init Event Listener
        $scope.initEvtListener();



    }]);
