app.controller('appCtrlPostRecon', ['Upload', '$timeout', '$filter', '$controller', '$rootScope', '$scope', '$http', '$compile', '_service', '_enum',
    function (Upload, $timeout, $filter, $controller, $rootScope, $scope, $http, $compile, _service, _enum) {
        $controller('appCtrlTaskForm', { $scope: $scope });

        // --------------------------------------------------------------------------------------------------------------------
        $scope.mvcController = "PostRecon";

        $scope.lineHeaderStatus = _service.loadResourceString("lbl_PostReconStatus");

        $scope.dgSetupEvents = {
            autoHeight: {
                isEnabled: true,
                minHeight: 320,
                offHeightAdj: 100,
                offHeightAdjSM: 100,
                offsetElements: ['#processtype_and_status']
            },
            selMode: "Row"
        };

        // --------------------------------------------------------------------------------------------------------------------
        // Click Run
        $scope.onClickRun = function (s, e) {
            $scope.requestAction($scope.eventPostRecon, 'msg_title_PostRecon', 'msg_msg_Confirm_PostRecon');
        };


        // --------------------------------------------------------------------------------------------------------------------
        $scope.prepareContinueRunTask = function () {
            // Set Process Type SELECT back to  last value
            if ($scope.running_task) {
                $scope.event.processingMethod = $scope.running_task.processing_method;
                $scope.event.allProcessingMethod = $scope.running_task.all_processing_method;
            }
        }


        // ---------------------------------------------------------------------------------------------------------------------
        // Post Recon
        $scope.eventPostRecon = "postrecon:postrecon";

        $scope.$on($scope.eventPostRecon, function (s, e) {

            $scope.resetTps();  // Reset Tps

            $http({
                url: "PostRecon/DoExec",            // 2.1.4.0 (2021-7-26)  Rename from PostRecon to DoExec
                method: "POST",
                headers: $scope.tokenHeader,
                data: { data: $scope.event }
            })
              .then(function (response) {
                  var data = response.data;
                  if (!data.isOK) {
                      _service.promptMessageBox(data);
                      $scope.getProcessLog();
                      $scope.onTaskCompleted();
                      if (data.tps) {
                          $scope.update_tps_fail(data.tps);
                      }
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
        });

        // ---------------------------------------------------------------------------------------------------------------------
        // All Processing Method
        $scope.onClickAllProcessingMethod = function () {
            if ($scope.event.allProcessingMethod) {
                $scope.event.processingMethod = null;
            }
        };

        // ---------------------------------------------------------------------------------------------------------------------
        $scope.isEnabledRun = function () {
            var ret = false;
            if ($scope.event.allProcessingMethod) {
                ret = true;
            } else {
                ret = ($scope.event.processingMethod) ? true : false;
            }
            return ret;
        };

      


        // ----------------------------------------------------------------------------------------------------------------------
        // Initial
        $scope.initLoad();
        $scope.initCheckRunningTask();                  // Check any task still running before by the same user
        $scope.getProcessLog();
        $scope.checkPromptInitMsg();                    // 1.9.3.0 (2018-5-30)  Workaround


    }]);