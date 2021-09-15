app.controller('appCtrlPolicyActivity', ['$controller', '$scope', function ($controller, $scope) {
    $controller('baseCtrlSubDataGrid', { $scope: $scope });


    $scope.cvActivities = [];

    $scope.dgSetup = {
        height: "300px",
        selMode: "Row"
    };

    $scope.eventGetData = "policyactivity:getdata";
    $scope.urlGetData = "PolicyActivity/GetData";
    $scope.cvItemsName = "cvActivity";

    // ----------------------------------------------------------------------------------------------
    // Init Event Listener
    $scope.initEvtListener();



}]);



//'use strict';

//// add controller to app module
//app.controller('appCtrlPolicyActivity', ['$scope', '$http', '$compile', '_service', function ($scope, $http, $compile, _service) {

//    $scope.dgSetup = {
//        height: "200px",
//        selMode: "Row"
//    };


//    // ----------------------------------------------------------------------------------------------
//    // Get Data
//    $scope.$on("policyactivity:getdata", function (s, e) {
//        GetData(e.PolicyId);
//    });


//    function GetData(policyId) {

//        $http({
//            url: "PolicyActivity/GetData",
//            method: "GET",
//            params: { "policyId": policyId },
//            headers: $scope.tokenHeader
//        })
//       .then(function (response) {
//           var data = _service.parseDateFormat(response.data);
//           $scope.cvActivity = new wijmo.collections.CollectionView(data);
//       })
//       .finally(function () {
//           // Hide loading spinner whether our call succeeded or failed.
//           //  $scope.loading = false;


//       });

//    }

//}]);
