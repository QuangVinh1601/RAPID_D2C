
app.controller('appCtrlPaymentExpress', ['$filter', '$controller', '$rootScope', '$scope', '$http', '$compile', '_service', '_enum', '$window',
    function ($filter, $controller, $rootScope, $scope, $http, $compile, _service, _enum, $window) {


        // -------------------------------------------------------------------------------

        $scope.minHeight = 750.0;
        $scope.iframe_height = $scope.minHeight;
       
        var app_win = angular.element($window);
        app_win.bind('resize', function () {
            $scope.refreshHeight();
        });

        $scope.refreshHeight = function () {
            var w = window,
              d = document,
              e = d.documentElement,
              g = d.getElementsByTagName('body')[0],
              windowHeight = w.innerHeight || e.clientHeight || g.clientHeight;

            $scope.iframe_height = windowHeight - 105.0;
            $scope.iframe_height = ($scope.iframe_height < $scope.minHeight) ? $scope.minHeight : $scope.iframe_height;
        };

        $scope.getHeight = function () {
            return $scope.iframe_height;
        };

        // -------------------------------------------------------------------------------
        $scope.$on("return:policy", function (s, e) {
            $scope.LocHrefWithToken("", "Policy");              // 2.1.5.0 (2021-9-2)
        });

        // ------------------------------------------------------------------------------------------------------------------------------------
        // Set Show Seach Bar
        $scope.setShowSearchBar = function (show) {
            if ($scope.$parent) {
                $scope.$parent.setShowSearchBar(show);
            }
        };

        $scope.setShowSearchBar(false);
        $scope.refreshHeight();
        $scope.promptInitMsg();
    }]);