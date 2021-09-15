app.controller('appCtrlPolicyTransaction', ['$controller', '$scope', function ($controller, $scope) {
    $controller('baseCtrlSubDataGrid', { $scope: $scope });


    $scope.cvTransaction = [];

    $scope.dgSetup = {
        height: "300px",
        selMode: "Row"
    };

    $scope.eventGetData = "policytransaction:getdata";
    $scope.urlGetData = "PolicyTransaction/GetData";
    $scope.cvItemsName = "cvTransaction";

    // ----------------------------------------------------------------------------------------------
    // Init Event Listener
    $scope.initEvtListener();



}]);






//// add controller to app module
//app.controller('appCtrlPolicyTransaction', ['$scope', '$http', '$compile', '_service', function ($scope, $http, $compile, _service) {

//    $scope.dgSetup = {
//        height: "300px",
//        selMode: "Row"
//    };


//    // ----------------------------------------------------------------------------------------------
//    // Get Data
//    $scope.$on("policytransaction:getdata", function (s, e) {
//        GetData(e.PolicyId);
//    });


//    function GetData(policyId) {

//        $http({
//            url: "PolicyTransaction/GetData",
//            method: "GET",
//            params: { "policyId": policyId },
//            headers: $scope.tokenHeader
//        })
//       .then(function (response) {
//           var data = _service.parseDateFormat(response.data);
//           $scope.cvTransaction = new wijmo.collections.CollectionView(data);
//       })
//       .finally(function () {
//           // Hide loading spinner whether our call succeeded or failed.
//           //  $scope.loading = false;


//       });

//    }


   


//}]);
