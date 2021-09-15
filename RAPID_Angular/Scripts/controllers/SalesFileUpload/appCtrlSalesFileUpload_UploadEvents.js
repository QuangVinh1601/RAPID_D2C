// add controller to app module
app.controller('appCtrlSalesFileUpload_UploadEvents', ['Upload', '$timeout', '$filter', '$controller', '$rootScope', '$scope', '$http', '$compile', '_service', '_enum',
    function (Upload, $timeout, $filter, $controller, $rootScope, $scope, $http, $compile, _service, _enum) {
        $controller('appCtrlTaskForm', { $scope: $scope });

        // --------------------------------------------------------------------------------------------------------------------
        $scope.mvcController = "SalesFileUploadUploadEvents";

        $scope.dgSetupEvents = {
            autoHeight: {
                isEnabled: true,
                minHeight: 295,
                offHeightAdj: 125,
                offHeightAdjSM: 125,
                offsetElements: ['#processtype_and_status']
            },
            selMode: "Row"
        };


        $scope.isShowFooterBar = true;     // Show Footer Bar

        $scope.lineHeaderStatus = _service.loadResourceString("lbl_SalesFileUploadStatus");
     
        // --------------------------------------------------------------------------------------------------------------------
        // Click Run
        $scope.onClickRun = function (s, e) {
            if ($scope.isProcessType($scope.event.processType, 'IDX_PROCESSTYPE_UPLOADSALESRECORDS')) {
                $scope.requestAction($scope.eventUploadRecord, 'msg_title_SalesFileUpload', 'msg_msg_Confirm_SalesUploadData');
            } else if ($scope.isProcessType($scope.event.processType, 'IDX_PROCESSTYPE_DELETESALESRECORDS')) {
                $scope.requestAction($scope.eventDeleteRecord, 'msg_title_SalesFileUpload', 'msg_msg_Confirm_SalesDeleteData');
            } else if ($scope.isProcessType($scope.event.processType, 'IDX_PROCESSTYPE_UPLOADSALESFILES')) {
                $scope.resetTps();  // Reset Tps
                $scope.doUploadFile();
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
                }
                if (key && $scope.lov_processtype) {
                    var lst = $filter('filter')($scope.lov_processtype, { key: key }, true);
                    if (lst.length > 0)
                        $scope.event.processType = lst[0].value;
                }
            }
        }


        // ---------------------------------------------------------------------------------------------------------------------
        // Upload Record
        $scope.eventUploadRecord = "sfu:uploadrecord";

        $scope.$on($scope.eventUploadRecord, function (s, e) {

            $scope.resetTps();  // Reset Tps

            $http({
                url: "SalesFileUploadUploadEvents/SalesRecordUpload",
                method: "POST",
                headers: $scope.tokenHeader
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
        // Upload File
        $scope.urlImportFile = "SalesFileUploadUploadEvents/SalesFileImport";
        $scope.processtype_importfile_key = "IDX_PROCESSTYPE_UPLOADSALESFILES";
        $scope.title_importfile_error = "msg_title_SalesFileUpload";

        //$scope.getImportParams = function (upload) {
        //    var params = {
        //        proc_id: $scope.proc_id,
        //        localFilePath: upload.localFilePath
        //    };
        //    return params;
        //};


        // ---------------------------------------------------------------------------------------------------------------------
        // Delete Record
        $scope.eventDeleteRecord = "sfu:deleterecord";

        $scope.$on($scope.eventDeleteRecord, function (s, e) {
            $scope.proc_id = null;
            var data = {
                proctype_arg: "IDX_PROCESSTYPE_DELETESALESRECORDS",
                status_arg: "IDX_PROCESSSTATUS_INPROGRESS"
            };

            $http({
                method: 'POST',
                url: 'SalesFileUploadUploadEvents/InsertProcessLog',
                headers: $scope.tokenHeader,
                data: data
            }).then(function (response) {
                var progressDesc = _service.loadResourceString("status_DeleteSalesRecordInProgress");
                if ($scope.callback_InsertProcessLog(response.data, progressDesc)) {
                    $scope.deleteRecord();
                }
            }, function (response) {

            });
        });

        $scope.deleteRecord = function () {

            var params = { proc_id: $scope.proc_id };

            $http({
                method: 'POST',
                url: 'SalesFileUploadUploadEvents/SalesRecordDelete',
                headers: $scope.tokenHeader,
                data: params
            }).then(function (response) {
                var data = response.data;
                $scope.tps.processStatus = data.processStatus;
                $scope.tps.progressDescription = data.progressDescription;
                $scope.tps.percentage = data.percentage;
                $scope.getProcessLog();
                $scope.onTaskCompleted();
                if (!data.isOK) {
                    _service.promptMessageBox(data);
                }
            }, function (response) {

            });

        };

        //// ---------------------------------------------------------------------------------------------------------------------
        //// PrecheckTab
        //$scope.$on("sfu:precheckerror", function (s, e) {
        //    $scope.isPreCheck = true;
        //});

        // ---------------------------------------------------------------------------------------------------------------------
        // Tab Click
        $scope.$on("sfu:tab_salesuploadevents", function (s, e) {
            $scope.$emit("mainform:currentform", $scope.formId);         // Change to Current Form
            //$scope.getProcessLog();
        });


        // ----------------------------------------------------------------------------------------------------------------------
        // Action after Task Completion
        $scope.onTaskCompleted = function () {
            // Refreshing Staging Table
            var form1 = $scope.findFormbyId('sfu_staging');
            if (form1) {
                form1.refreshStagingTable(true);         // Show All Records
            }
            // PreCheck Error 
            var form2 = $scope.findFormbyId('precheck_upload');
            if (form2) {
                form2.isShowPreCheckTab();
                form2.refreshData(true);                // Show All Records
            }
        };

        // ----------------------------------------------------------------------------------------------------------------------
        // Init Load (overload)
        $scope.initLoad = function () {

            //// Not Show Search Bar          
            //$scope.setShowSearchBar(false);

            var e_m = {
                scope: $scope,
                formId: $scope.formId,
                cfgName: "task_event"
            };
            $scope.$emit('mainform:loaded', e_m);
        };


        // ----------------------------------------------------------------------------------------------------------------------
        // Initial
        $scope.initLoad();
        $scope.initCheckRunningTask();                  // Check any task still running before by the same user
        $scope.getProcessLog();


        // ---------------------------------------------------------------------------------------------------------------------
        //$scope.tps.startTime = $scope.today;
        //$scope.tps.processStatus = "In Progress (Processing Time: 0 hr 0 min 10 sec)";
        //$scope.tps.progressDescription = "Verifying and Uploading Sales Records, please wait ....";
        //$scope.tps.percentage = 52.25;

    }]);
