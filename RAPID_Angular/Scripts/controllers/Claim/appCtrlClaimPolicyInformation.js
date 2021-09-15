app.controller('appCtrlClaimPolicyInformation', ['$controller', '$scope', '$rootScope', '$http', '$compile', '_enum', '_service',
    function ($controller, $scope, $rootScope, $http, $compile, _enum, _service) {
        $controller('baseCtrlSubEditForm', { $scope: $scope });


        $scope.pol = [];
        $scope.cvBenefitCode = [];

        $scope.master_index_key = "ClaimId";



        $scope.dgSetup = {
            height: "100px",
            selMode: "Row"
        };


        // ----------------------------------------------------------------------------------------------------------------------
        // Get Data
        $scope.eventGetData = "claimpolicyinformation:getdata";
        $scope.urlGetData = "ClaimPolicyInformation/GetData";

        // ----------------------------------------------------------------------------------------------------------------------
        // Init Event Listener
        $scope.initEvtListener();


        // -------------------------------------------------------------------------------------------------------
        // Get Data 
        $scope.loadingStatus = "";          // Loading Status
        $scope.getData = function (params, option) {

            // Clear existing data firstly
            $scope.pol = [];
            $scope.cvBenefitCode = [];


            // Loading Data.....
            $scope.loadingStatus = _service.loadResourceString("status_LoadingData");

            $http({
                url: $scope.urlGetData,
                method: "POST",
                data: params,
                headers: $scope.tokenHeader
            })
           .then(function (response) {
               var data = _service.parseDateFormat(response.data);
               if (data.pol) {
                   $scope.pol = _service.decryptRecordFields(data.pol); // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection
               }
               if (data.benefit_code) {
                   $scope.cvBenefitCode = new wijmo.collections.CollectionView(data.benefit_code);
               }
           })
            .finally(function () {
                $scope.loadingStatus = "";
            });

        };



    }]);