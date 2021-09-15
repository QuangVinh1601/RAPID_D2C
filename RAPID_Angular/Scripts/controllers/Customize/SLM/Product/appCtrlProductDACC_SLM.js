app.controller('appCtrlProductDACC_SLM', ['$controller', '$scope', '$rootScope', '$http', '$compile', '_enum', '_service',
    function ($controller, $scope, $rootScope, $http, $compile, _enum, _service) {
        $controller('baseCtrlSubEditForm', { $scope: $scope });

        // -------------------------------------------------------------------------------------------
        $scope.dacc = {};

        // -------------------------------------------------------------------------------------------------------
        // Get Data 
        $scope.eventGetData = "productdacc:getdata";
        $scope.urlGetData = "ProductDACC/GetData";
        $scope.cvItemName = "dacc";          // Refer to CollectionView key

        $scope.perm = $scope.partial_dacc.perm;      // Permission

        $scope.master_index_key = "ProductId";
        $scope.index_key = "id";

        // Update
        $scope.urlUpdate = "ProductDACC/Update";

        // Cancel
        $scope.eventCancel = "productdacc:cancel";

        // ----------------------------------------------------------------------------------------------
        // Init Event Listener
        $scope.initEvtListener();


        // --------------------------------------------------------------------------------------------------------
        // CONFIRM

        $scope.onClickConfirm = function () {
            // Save Data 
            if (angular.equals($scope.operMode, _enum.CRUD.Update)) {
                $http({
                    method: 'POST',
                    url: $scope.urlUpdate,
                    headers: $scope.tokenHeader,
                    data: { rec1: $scope[$scope.cvItemName], rec2: null }
                }).then(function (response) {
                    $scope.callback_Action(response.data);
                }, function (response) {

                });
            }
        };


    }]);
