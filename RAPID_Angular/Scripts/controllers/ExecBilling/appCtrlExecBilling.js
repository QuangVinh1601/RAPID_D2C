app.controller('appCtrlExecBilling', ['Upload', '$timeout', '$filter', '$controller', '$rootScope', '$scope', '$http', '$compile', '_service', '_enum',
    function (Upload, $timeout, $filter, $controller, $rootScope, $scope, $http, $compile, _service, _enum) {
        $controller('appCtrlTaskForm', { $scope: $scope });

        // --------------------------------------------------------------------------------------------------------------------
        $scope.mvcController = "ExecBilling";

        $scope.lineHeaderStatus = _service.loadResourceString("lbl_ExecuteBillingStatus");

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
            $scope.requestAction($scope.eventExecBilling, 'msg_title_BillingExecute', 'msg_msg_Confirm_BillingExecute');
        };


        // --------------------------------------------------------------------------------------------------------------------
        $scope.prepareContinueRunTask = function () {
            // Set Process Type SELECT back to  last value
            if ($scope.running_task) {
                $scope.event.processingMethod = $scope.running_task.processing_method;
                $scope.event.allProcessingMethod = $scope.running_task.all_processing_method;
                $scope.event.date1 = _service.parseDateFormat($scope.running_task.bill_to_date);
                $scope.event.date2 = _service.parseDateFormat($scope.running_task.post_date);
            }
        }


        // ---------------------------------------------------------------------------------------------------------------------
        // Exec Billing
        $scope.eventExecBilling = "execbilling:exec";

        $scope.$on($scope.eventExecBilling, function (s, e) {

            $scope.resetTps();  // Reset Tps

            $http({
                url: "ExecBilling/DoExec",      // 2.1.4.0 (2021-7-26)   Rename from ExecBilling to DoExec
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