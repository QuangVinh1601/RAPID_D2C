app.controller('appCtrlContactServiceRequest', ['$controller', '$scope', '$rootScope', '$http', '$compile', '_enum', '_service',
    function ($controller, $scope, $rootScope, $http, $compile, _enum, _service) {
        $controller('baseCtrlServiceRequest', { $scope: $scope });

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
            height: "300px",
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

        $scope.mvcController = "ContactServiceRequests";
        $scope.master_index_key = "ContactId";
        $scope.index_key = "ServiceRequestId";

        // -------------------------------------------------------------------------------------------------------
        $scope.SubSelected = {};            // Seleted Item from Sub datagrid

        // -------------------------------------------------------------------------------------------------------
        // Get Data 
        $scope.eventGetData = "contactservicerequest:getdata";
        $scope.urlGetData = "ContactServiceRequests/GetData";
        $scope.cvItemsName = "cvServiceRequest";          // Refer to CollectionView

        // Add New 
        $scope.eventRequestAddNew = "contactservicerequest:request_addnew";
        $scope.titleAddNew = "msg_title_Insert_ServiceRequest";
        $scope.msgAddNew = "msg_msg_Request_InsertRecord";

        $scope.urlValidateAddNew = "ContactServiceRequests/ValidateAddNewOrUpdate";
        $scope.urlAddNew = "ContactServiceRequests/AddNew";

        // Update
        $scope.urlValidateUpdate = "ContactServiceRequests/ValidateAddNewOrUpdate";
        $scope.urlUpdate = "ContactServiceRequests/Update";


        // Delete
        $scope.eventRequestDelete = "contactservicerequest:request_delete";
        $scope.titleDelete = "msg_title_Delete_ServiceRequest";
        $scope.msgDelete = "msg_msg_Request_DeleteRecord";

        $scope.eventDelete = "contactservicerequest:delete";
        $scope.urlDelete = "ContactServiceRequests/Delete";


        // Context Menu
        $scope.cxtMnu = $scope.partial_csr.cxtMnu;       //  Context Menu

        // ----------------------------------------------------------------------------------------------
        // Init Event Listener
        $scope.initEvtListener();



    }]);

