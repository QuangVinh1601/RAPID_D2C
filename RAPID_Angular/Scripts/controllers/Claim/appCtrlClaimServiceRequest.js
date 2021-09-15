'use strict';

app.controller('appCtrlClaimServiceRequest', ['$controller', '$scope', '$rootScope', '$http', '$compile', '_enum', '_service',
    function ($controller, $scope, $rootScope, $http, $compile, _enum, _service) {
        $controller('baseCtrlServiceRequest', { $scope: $scope });

        $scope.showButtons = false;

        // -----------------------------------------------------------------------------------------------
        // Local Controller Scope Variables
        $scope.cvServiceRequest = [];
        $scope.dgServiceRequest = null;                      // Please declare this here, otherwise selectGridRecordByIdx() not work    

        $scope.lov_contactname = [];

        $scope.action = {
            event: null
        };


        // -------------------------------------------------------------------------------------------------------

        $scope.dgSetup = {
            height: "275px",
            selMode: "Row"
        };

        // Edit Form Button. Always Enable.
        $scope.isEnabled = {
            confirm: true,
            cancel: true
        };

        $scope.parent = $scope.$parent.$parent.$parent;  // navCtrl

        $scope.dgCtrlName = "dgServiceRequest";              //  Refer to ctrlName of gridWrapper 
        $scope.editFormName = "edit_servicerequest";         //  Refer to Edit Form Name

        $scope.operMode = _enum.CRUD.Read;

        $scope.mvcController = "ClaimServiceRequest";
        $scope.master_index_key = "ClaimId";
        $scope.index_key = "ServiceRequestId";

        // -------------------------------------------------------------------------------------------------------
        $scope.SubSelected = {};            // Seleted Item from Sub datagrid

        // -------------------------------------------------------------------------------------------------------
        // Get Data 
        $scope.eventGetData = "claimservicerequest:getdata";
        $scope.urlGetData = "ClaimServiceRequest/GetData";
        $scope.cvItemsName = "cvServiceRequest";          // Refer to CollectionView

        // Add New 
        $scope.eventRequestAddNew = "claimservicerequest:request_addnew";
        $scope.titleAddNew = "msg_title_Insert_ServiceRequest";
        $scope.msgAddNew = "msg_msg_Request_InsertRecord";

        $scope.urlValidateAddNew = "ClaimServiceRequest/ValidateAddNewOrUpdate";
        $scope.urlAddNew = "ClaimServiceRequest/AddNew";

        // Update
        $scope.urlValidateUpdate = "ClaimServiceRequest/ValidateAddNewOrUpdate";
        $scope.urlUpdate = "ClaimServiceRequest/Update";


        // Delete
        $scope.eventRequestDelete = "claimservicerequest:request_delete";
        $scope.titleDelete = "msg_title_Delete_ServiceRequest";
        $scope.msgDelete = "msg_msg_Request_DeleteRecord";

        $scope.eventDelete = "claimservicerequest:delete";
        $scope.urlDelete = "ClaimServiceRequest/Delete";


        // Context Menu
        $scope.cxtMnu = $scope.partial_csr.cxtMnu;       //  Context Menu

        // ----------------------------------------------------------------------------------------------
        // Init Event Listener
        $scope.initEvtListener();

}]);
