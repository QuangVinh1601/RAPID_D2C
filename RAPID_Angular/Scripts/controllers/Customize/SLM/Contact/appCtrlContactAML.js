app.controller('appCtrlContactAML',  ['$controller', '$scope', '$rootScope', '$http', '$compile', '_enum', '_service',
    function ($controller, $scope, $rootScope, $http, $compile, _enum, _service) {
        $controller('baseCtrlSubEditForm', { $scope: $scope });

        // -------------------------------------------------------------------------------------------
        $scope.AML = {};

        // -------------------------------------------------------------------------------------------------------
        // Get Data 
        $scope.eventGetData = "contactaml:getdata";
        $scope.urlGetData = "ContactAML/GetData";
        $scope.cvItemName = "AML";          // Refer to CollectionView key

        //
        $scope.sr = $scope.partial_aml.sr;          // Service Type and SubType value if invoke Service Request
        $scope.perm = $scope.partial_aml.perm;      // Permission

        $scope.master_index_key = "ContactId";      
        $scope.index_key = "Id";
        $scope.effDate_key = "C_TransEffDate";

        // -----------------------------------------------------------------------------------------------------
        // Service Request
        $scope.eventServiceRequestAddNew = "contactservicerequest:request_addnew";

        // Update
        $scope.eventUpdate = "contactaml:update";         
        $scope.eventUpdateSR = "contactaml:update:servicerequest";       
        $scope.urlUpdate = "ContactAML/Update";

        // Cancel
        $scope.eventCancel = "contactaml:cancel";

        // ----------------------------------------------------------------------------------------------
        // Init Event Listener
        $scope.initEvtListener();


    }]);


