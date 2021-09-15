app.controller('appCtrlClaimHomeContentAddr', ['$controller', '$scope', '$rootScope', '$http', '$compile', '_enum', '_service',
    function ($controller, $scope, $rootScope, $http, $compile, _enum, _service) {
        $controller('baseCtrlSubEditForm', { $scope: $scope });

        $scope.showButtons = false;

        // -------------------------------------------------------------------------------------------
        $scope.hca = {};

        // -------------------------------------------------------------------------------------------------------
        // Get Data 
        $scope.eventGetData = "claimhomecontentaddr:getdata";
        $scope.urlGetData = "ClaimHomeContentAddr/GetData";
        $scope.cvItemName = "hca";          // Refer to CollectionView key

 

        $scope.master_index_key = "ClaimId";      
        $scope.index_key = "ClaimHomeContentId";


        // ----------------------------------------------------------------------------------------------
        // Init Event Listener
        $scope.initEvtListener();


    }]);


