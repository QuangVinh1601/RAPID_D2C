app.controller('appCtrlContactSegmentationData', ['$controller', '$scope', '$rootScope', '$http', '$compile', '_enum', '_service',
    function ($controller, $scope, $rootScope, $http, $compile, _enum, _service) {
        $controller('baseCtrlSubEditForm', { $scope: $scope });

        // -------------------------------------------------------------------------------------------
        $scope.SegmentationData = {};

        // -------------------------------------------------------------------------------------------------------
        // Get Data 
        $scope.eventGetData = "contactsegmentation:getdata";
        $scope.urlGetData = "ContactSegmentationData/GetData";
        $scope.cvItemName = "SegmentationData";          // Refer to CollectionView key

        //
        $scope.sr = $scope.partial_seg.sr;          // Service Type and SubType value if invoke Service Request
        $scope.perm = $scope.partial_seg.perm;      // Permission

        $scope.master_index_key = "ContactId";      
        $scope.index_key = "ContactSegmentationId";
        $scope.effDate_key = "TransEffDate_";

        // -----------------------------------------------------------------------------------------------------
        // Service Request
        $scope.eventServiceRequestAddNew = "contactservicerequest:request_addnew";

        // Update
        $scope.eventUpdate = "contactsegmentation:saveupdate";
        $scope.eventUpdateSR = "contactsegmentation:saveupdate:servicerequest";
        $scope.urlUpdate = "ContactSegmentationData/Update";

        // Cancel
        $scope.eventCancel = "contactsegmentation:cancel";

        // ----------------------------------------------------------------------------------------------
        // Init Event Listener
        $scope.initEvtListener();


    }]);


