
app.controller('appCtrlPolicyServiceRequest', ['$controller', '$scope', '$rootScope', '$http', '$compile', '_enum', '_service',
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

        $scope.mvcController = "PolicyServiceRequests";
        $scope.master_index_key = "PolicyId";
        $scope.index_key = "ServiceRequestId";

        // -------------------------------------------------------------------------------------------------------
        $scope.SubSelected = {};            // Seleted Item from Sub datagrid

        // -------------------------------------------------------------------------------------------------------
        // Get Data 
        $scope.eventGetData = "policyservicerequest:getdata";
        $scope.urlGetData = "PolicyServiceRequests/GetData";
        $scope.cvItemsName = "cvServiceRequest";          // Refer to CollectionView

        // Add New 
        $scope.eventRequestAddNew = "policyservicerequest:request_addnew";
        $scope.titleAddNew = "msg_title_Insert_ServiceRequest";
        $scope.msgAddNew = "msg_msg_Request_InsertRecord";

        $scope.urlValidateAddNew = "PolicyServiceRequests/ValidateAddNewOrUpdate";
        $scope.urlAddNew = "PolicyServiceRequests/AddNew";

        // Update
        $scope.urlValidateUpdate = "PolicyServiceRequests/ValidateAddNewOrUpdate";
        $scope.urlUpdate = "PolicyServiceRequests/Update";


        // Delete
        $scope.eventRequestDelete = "policyservicerequest:request_delete";
        $scope.titleDelete = "msg_title_Delete_ServiceRequest";
        $scope.msgDelete = "msg_msg_Request_DeleteRecord";

        $scope.eventDelete = "policyservicerequest:delete";
        $scope.urlDelete = "PolicyServiceRequests/Delete";


        // Context Menu
        $scope.cxtMnu = $scope.partial_csr.cxtMnu;       //  Context Menu

        // ----------------------------------------------------------------------------------------------
        // Init Event Listener
        $scope.initEvtListener();



    }]);



//'use strict';

//// add controller to app module
//app.controller('appCtrlPolicyServiceRequest', ['$scope', '$http', '$compile', '_service', function ($scope, $http, $compile, _service) {

//    $scope.dgSetup = {
//        height: "200px",
//        selMode: "Row"
//    };


//    // ----------------------------------------------------------------------------------------------
//    // Get Data
//    $scope.$on("policyservicerequest:getdata", function (s, e) {
//        GetData(e.PolicyId);
//    });


//    function GetData(policyId) {

//        $http({
//            url: "PolicyServiceRequest/GetData",
//            method: "GET",
//            params: { "policyId": policyId },
//            headers: $scope.tokenHeader
//        })
//       .then(function (response) {
//           var data = _service.parseDateFormat(response.data);
//           $scope.cvServiceRequest = new wijmo.collections.CollectionView(data);
//       })
//       .finally(function () {
//           // Hide loading spinner whether our call succeeded or failed.
//           //  $scope.loading = false;


//       });

//    }

//}]);
