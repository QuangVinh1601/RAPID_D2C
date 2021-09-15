app.controller('appCtrlIndividualCorrespondence', ['Upload', '$timeout', '$filter', '$controller', '$rootScope', '$scope', '$http', '$compile', '_service', '_enum',
    function (Upload, $timeout, $filter, $controller, $rootScope, $scope, $http, $compile, _service, _enum) {
        $controller('baseCtrlCorrespondence', { $scope: $scope });
        
        // --------------------------------------------------------------------------------------------------------------------
        $scope.mvcController = "IndividualCorrespondence";

        $scope.isRunning = false;

        $scope.dgSetupHistories = {
            autoHeight: {
                isEnabled: true,
                minHeight: 320,
                offHeightAdj: 100,
                offHeightAdjSM: 100,
                offsetElements: ['#IndvCorrespondence']
            },
            selMode: "Row"
        };

        // ------------------------------------------------------------------------------------------------------------------------------------
        // Return to Policy
        $scope.onReturnToPolicy = function () {
            //var url = $scope.url.appPath + "Policy";
            //window.location.href = encodeURI(url);
            $scope.LocHrefWithToken("", "Policy");
        };

        // -----------------------------------------------------------------------------------------------------------------------------------
        // Generate Correspondence
        $scope.onClickRun = function (id, corr_type, prod_type) {
            var e = {
                id: id,
                corr_type: corr_type,
                prod_type: prod_type
            };
            $scope.requestAction($scope.eventGenerateCorrespondence, 'msg_title_Correspondence', 'msg_msg_Confirm_GenerateCorrespondence', e);
        };

        $scope.eventGenerateCorrespondence = "individualcorrespondence:generate";
        $scope.$on($scope.eventGenerateCorrespondence, function (s, e) {
            if (e) {
                $scope.loadingStatus = _service.stringFormat(_service.loadResourceString("status_GenerateCorrespondence_Individual"),
                                             e.corr_type, e.prod_type);
                $scope.resetTps();  // Reset Tps
                $http({
                    url: "IndividualCorrespondence/GenerateCorrespondence",
                    method: "POST",
                    headers: $scope.tokenHeader,
                    data: { id: e.id }
                })
                  .then(function (response) {
                      var data = response.data;
                      if (!data.isOK) {
                          _service.promptMessageBox(data);
                          $scope.onTaskCompleted();
                      }
                      // 2.1.4.0 (2021-7-14)
                      if (data.jwt) {
                          $scope.taskMonitor(null, data.jwt);
                          $scope.isRunning = true;
                      }
                      //if (data.guid) {
                      //    $scope.taskMonitor(data.guid);
                      //    $scope.isRunning = true;
                      //}
                  })
                  .finally(function (response) {
                  });

            }
        
        });

        // -----------------------------------------------------------------------------------------------------------------------------------
        $scope.onTaskCompleted = function () {
            $scope.isRunning = false;
            $scope.loadingStatus = null;          // Loading Status
            $scope.getHistory();
        };



        // ----------------------------------------------------------------------------------------------------------------------------------
        // Init
        $scope.initLoad();
        $scope.getHistory();

    }]); 