app.controller('appCtrlPolicyLoanInfo', ['$controller', '$scope', '$rootScope', '$http', '$compile', '_enum', '_service',
    function ($controller, $scope, $rootScope, $http, $compile, _enum, _service) {
        $controller('baseCtrlSubEditForm', { $scope: $scope });


        // -------------------------------------------------------------------------------------------------------
        // Get Data Event
        $scope.eventGetData = "policyloaninfo:getdata";
        $scope.urlGetData = "PolicyLoanInfo/GetData";

        $scope.loan = {};
        $scope.master_index_key = "PolicyId";

        // -------------------------------------------------------------------------------------------------------
        // Get Data 
        $scope.getData = function (params, option) {

            // Clear existing data firstly
            $scope.loan = {};

            $http({
                url: $scope.urlGetData,
                method: "GET",
                params: params,
                headers: $scope.tokenHeader
            })
           .then(function (response) {
               var data = _service.parseDateFormat(response.data);
               if (data.loan) {
                   $scope.loan = data.loan;
               }
           })
            .finally(function () {
            });
        };


        // --------------------------------------------------------------------------------------------------------
        // Init Event Listener
        $scope.initEvtListener();


    }]);

