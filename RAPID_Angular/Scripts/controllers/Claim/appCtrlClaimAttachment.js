app.controller('appCtrlClaimAttachment', ['Upload', '$timeout', '$controller', '$scope', '$http', '$compile', '_enum', '_service',
    function (Upload, $timeout, $controller, $scope, $http, $compile, _enum, _service) {
        $controller('baseCtrlAttachment', { $scope: $scope });

        $scope.showButtons = false;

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
            height: "275px",
            selMode: "Row"
        };

        $scope.master_index_key = 'ClaimId';
        $scope.index_key = 'ClaimAttachmentId';

        $scope.mvcController = 'ClaimAttachment';

        // Get Data
        $scope.eventGetData = "claimattachment:getdata";
        $scope.urlGetData = "ClaimAttachment/GetData";

        // Add New 
        $scope.eventRequestAddNew = "claim_attachment:request_add_new";
        $scope.titleAddNew = "msg_title_Insert_ClaimAttachment";
        $scope.msgAddNew = "msg_msg_Request_InsertRecord";
        $scope.urlAddNew = "ClaimAttachment/AddNew";

        // Update
        $scope.urlUpdate = "ClaimAttachment/Update";

        // Delete 
        $scope.eventRequestDelete = "claim_attachment:request_delete";
        $scope.titleDelete = "msg_title_Delete_ClaimAttachment";
        $scope.msgDelete = "msg_msg_Request_DeleteRecord";
        $scope.urlDelete = "ClaimAttachment/Delete";

        // Invalid
        $scope.titleInvalid = 'msg_title_Invalid_ClaimAttachment';

        $scope.SubSelected = {};            // Seleted Item from Sub datagrid



        // ----------------------------------------------------------------------------------------------
        // Init Event Listener
        $scope.initEvtListener();



    }]);






//'use strict';


//app.controller('appCtrlClaimAttachment', ['$controller', '$scope', '$compile', function ($controller, $scope, $compile) {
//    $controller('baseCtrlSubDataGrid', { $scope: $scope });







//    $scope.cvAttachment = [];

//    $scope.dgSetup = {
//        height: "275px",
//        selMode: "Row"
//    };





//    // ----------------------------------------------------------------------------------------------------------------------
//    // Get Data
//    $scope.eventGetData = "claimattachment:getdata";
//    $scope.urlGetData = "ClaimAttachment/GetData";
//    $scope.cvItemsName = "cvAttachment";

//    // ----------------------------------------------------------------------------------------------
//    // Init Event Listener
//    $scope.initEvtListener();

//}]);
