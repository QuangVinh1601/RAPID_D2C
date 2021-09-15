app.controller('appCtrlSalesFileUpload_UploadEvents_SLM', ['Upload', '$timeout', '$filter', '$controller', '$rootScope', '$scope', '$http', '$compile', '_service', '_enum',
    function (Upload, $timeout, $filter, $controller, $rootScope, $scope, $http, $compile, _service, _enum) {
        $controller('appCtrlSalesFileUpload_UploadEvents', { $scope: $scope });


        // Customization for SLM Version

        // --------------------------------------------------------------------------------------------------------------------
        // Click Run
        $scope.onClickRun = function (s, e) {
            if ($scope.isProcessType($scope.event.processType, 'IDX_PROCESSTYPE_UPLOADSALESRECORDS')) {
                $scope.requestAction($scope.eventUploadRecord, 'msg_title_SalesFileUpload', 'msg_msg_Confirm_SalesUploadData');
            } else if ($scope.isProcessType($scope.event.processType, 'IDX_PROCESSTYPE_DELETESALESRECORDS')) {
                $scope.requestAction($scope.eventDeleteRecord, 'msg_title_SalesFileUpload', 'msg_msg_Confirm_SalesDeleteData');
            } else if ($scope.isProcessType($scope.event.processType, 'IDX_PROCESSTYPE_UPLOADSALESFILES')) {
                $scope.doUploadFile();
            } else if ($scope.isProcessType($scope.event.processType, 'IDX_PROCESSTYPE_GENERATERESPONSEFILES')) {
                $scope.requestAction($scope.eventGenerateResponseFile, 'msg_title_SalesFileUpload', 'msg_msg_Confirm_GenerateResponseFiles');
            }
        };

        // --------------------------------------------------------------------------------------------------------------------
        $scope.prepareContinueRunTask = function () {
            // Set Process Type SELECT back to  last value
            if ($scope.running_task) {
                var key = null;
                switch ($scope.running_task.task_name) {
                    case "SalesFileImport":
                        key = "IDX_PROCESSTYPE_UPLOADSALESFILES";
                        break;
                    case "SalesRecordValidationAndUpload":
                        key = "IDX_PROCESSTYPE_UPLOADSALESRECORDS";
                        break;
                    case "Export_SFU_Response_Files":
                        key = "IDX_PROCESSTYPE_GENERATERESPONSEFILES";
                        break;
                }
                if (key && $scope.lov_processtype) {
                    var lst = $filter('filter')($scope.lov_processtype, { key: key }, true);
                    if (lst.length > 0)
                        $scope.event.processType = lst[0].value;
                }
            }
        }

        // ---------------------------------------------------------------------------------------------------------------------
        // 
        $scope.eventGenerateResponseFile = "sfu:generateresponsefile";

        $scope.$on($scope.eventGenerateResponseFile, function (s, e) {
     
            $scope.resetTps();  // Reset Tps
            $http({
                url: "SalesFileUploadUploadEvents/ExportSFUResponseFiles",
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
                  if (data.guid) {
                      $scope.taskMonitor(data.guid);
                      $scope.isRunning = true;
                  }
              })
              .finally(function (response) {
              });
        });
    }]);