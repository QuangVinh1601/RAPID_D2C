app.controller('appCtrlContactSegmentationData_BSOMPO', ['$controller', '$scope', '$rootScope', '$http', '$compile', '_enum', '_service',
    function ($controller, $scope, $rootScope, $http, $compile, _enum, _service) {
        $controller('appCtrlContactSegmentationData', { $scope: $scope });

        $scope.onChangeOccupationalCategory = function () {
            if ($scope.SegmentationData) {
                if ($scope.SegmentationData.OccupationalCategory) {
                    $http({
                        method: 'POST',
                        url: 'ContactSegmentationData/GetOccupationClass',
                        headers: $scope.tokenHeader,
                        data: { occ_cat: $scope.SegmentationData.OccupationalCategory }
                    }).then(function (response) {
                        var data = response.data;
                        if (data.occ_cls) {
                            $scope.SegmentationData.OccupationClass = data.occ_cls;
                        }
                    }, function (response) {
                    });
                }
            }
        };

    }]);
