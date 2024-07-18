app.controller('appCtrlTaskForm', ['Upload', '$timeout', '$filter', '$controller', '$rootScope', '$scope', '$http', '$compile', '_service', '_enum',
    function (Upload, $timeout, $filter, $controller, $rootScope, $scope, $http, $compile, _service, _enum) {

        // ----------------------------------------------------------------------------------------------------------------------------------

        $scope.mvcController = null;
       
        $scope.export_dlg = null;

        $scope.export = null;               // Export File Information
        $scope.remove_files = [];

        $scope.lineHeaderStatus = null;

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

        // ----------------------------------------------------------------------------------------------------------------------------------
        // Lock Button (or Control) if Update Data in Progress
        $scope.isRunning = false;

        // ----------------------------------------------------------------------------------------------------------------------------------
        // Event Variable
        $scope.event = {
            processType: null,
            processingMethod: null,
            allProcessingMethod: false,
            fileName: null,
            date1: $scope.today,
            date2: $scope.today
        };

        $scope.cvEvents = [];   

        // ---------------------------------------------------------------------------------------------------------------------------------------
        $scope.formId = "task_event";

        $scope.initLoad = function () {
                 
            $scope.setShowSearchBar(false);      // Not Show Search Bar 
            $scope.setShowFooterBar(false);      // Not Show Footer Bar

            var e_m = {
                scope: $scope,
                formId: $scope.formId,
                cfgName: "task_event"
            };
            $scope.$emit('mainform:loaded', e_m);
        };

        // ------------------------------------------------------------------------------------------------------------------------------------
        // Set Show Search Bar
        $scope.setShowSearchBar = function (show) {
            if ($scope.$parent) {
                $scope.$parent.setShowSearchBar(show);
            }
        };

        // ------------------------------------------------------------------------------------------------------------------------------------
        // Set Show Footer Bar
        $scope.setShowFooterBar = function (show) {
            if ($scope.$parent) {
                $scope.$parent.setShowFooterBar(show);
            }
        };

        // ----------------------------------------------------------------------------------------------------------------------------------
        // Click Run
        $scope.onClickRun = function (s, e) {
            // This should be overriden by devired controller. 
        };

        // ----------------------------------------------------------------------------------------------------------------------------------
        // Get Process Log
        $scope.isGetProcessLog = true;                  // 1.9.9.0 (2018-8-7)

        $scope.getProcessLog = function () {

            // 1.9.9.0 (2018-8-7)
            if ($scope.isGetProcessLog) {

                $('html, body').css("cursor", "wait");      // 1.9.8.0 (2018-8-3)

                $scope.cvEvents = [];
                var url = $scope.mvcController + "/GetProcessLog";
                $http({
                    method: 'POST',
                    url: url,
                    headers: $scope.tokenHeader,
                    data: null
                }).then(function (response) {

                    $('html, body').css("cursor", "auto");  // 1.9.8.0 (2018-8-3)

                    var data = _service.parseDateFormat(response.data);
                    $scope.cvEvents = new wijmo.collections.CollectionView(data);

                }, function (response) {
                    $('html, body').css("cursor", "auto");  // 1.9.8.0 (2018-8-3)
                });


            }
           
        };

        // ----------------------------------------------------------------------------------------------------------------------------------
        // Action after Task Completion
        $scope.onTaskCompleted = function () {
            // This should be overriden by devired controller. 
        };

        // ----------------------------------------------------------------------------------------------------------------------------------
        // Request Action
        $scope.requestAction = function (event, title, content, option) {
            $scope.$emit("messageBox:show",
          {
              clickAction1: event,
              clickOption1: option,
              convert: true,
              icon: 'warning',
              title: title,
              content: content,
              button1: 'btn_Yes',
              button2: 'btn_No',
              style_btn1: '',
              style_btn2: ''
          });

        };

        // ----------------------------------------------------------------------------------------------------------------------------------
        // Process Type
        $scope.isProcessType = function (v, k) {
            var ret = false;
            if (v && k && $scope.lov_processtype) {
                var lst = $filter('filter')($scope.lov_processtype, { key: k, value: v }, true);
                if (lst.length > 0) {
                    ret = true;
                }
            }
            return ret;
        }

        $scope.onChangeProcessType = function () {
            $scope.resetFileInput(); // Reset File Name Input
        };


        // ----------------------------------------------------------------------------------------------------------------------------------
        // Rapid Task Hub
        // 2.0.1.0 (2018-8-22)    Add Debug Log and handle reconnect 

        $.connection.rapidTaskHub.client.update_progress = function (connectionid, taskid, tps) {

            // Update last access time for SignalR
            $scope.updateTimeSignalR();

            // Update Progress 
            $scope.tps = _service.parseDateFormat(tps);
            $scope.$apply();

            if (tps.isCompleted == true) {
                $scope.update_isRunningTask(false);          // 2.0.1.0 (2018-8-21)
                $.connection.hub.stop();
                $scope.getProcessLog();     //  Update ProcessLog
                $scope.onTaskCompleted();   //  Action after Task Completion if need
                $scope.isRunning = false;   //  Unlock
                if (!$scope.tps.isOK) {     //  Prompt error message
                    _service.promptMessageBox($scope.tps);
                } else {
                    // If provide export file info.....
                    $scope.prepareExportFile();
                }
            }
        };

        $.connection.hub.error(function (error) {
            // 2.2.2.0 (2022-1-21)   Remove this due (CWE ID 117)
            //if ($scope.hub_logging) {
            //    console.log('*****SignalR error: ' + error)
            //}
        });

        $.connection.hub.reconnecting(function () {
            if ($scope.hub_logging) {
                console.log("*****hub.reconnecting");
            }
        });

        $.connection.hub.reconnected(function () {
            if ($scope.hub_logging) {
                console.log("*****hub.reconnected");
            }
        });

        // 2.0.1.0 (2018-8-22)   If lost connection during running task, make reconnect
        $.connection.hub.disconnected(function () {

            // Logging
            if ($scope.hub_logging) {
                console.log("*****hub.disconnected");
                if ($.connection.hub.lastError) {
                    console.log("*****reason: " + $.connection.hub.lastError.message);
                }
            }

            // If lost connection during running task, make reconnect
            if ($scope.isRunningTask) {
                setTimeout(function () {
                    if ($scope.hub_logging) {
                        console.log("*****hub.start (Restart)");
                    }
                    $.connection.hub.start();
                }, 1000); // Restart connection after 1 seconds.
            }

        });

        // 2.1.3.0 (2021-5-28)  Fix the issue if there is no file exported.
        // This function can be overwriten if needs.
        $scope.prepareExportFile = function () {
            if ($scope.tps.export) {
                $scope.export = $scope.tps.export;
                if ($scope.export.files !== 'undefined') {
                    if (Array.isArray($scope.export.files)) {
                        if ($scope.export.files.length > 0) {
                            if ($scope.export_dlg) {
                                $scope.export_dlg.show(false);
                                $scope.export_dlg.invalidate(false);
                            }
                        } else {
                            _service.promptMessageBox({
                                convert: true,
                                icon: 'warning',
                                title: $scope.export.title,
                                content: $scope.export.content,
                                button1: 'btn_OK',
                                style_btn1: ''
                            });
                        }
                    }
                }
               
            }
        };

        // 2.1.4.0 (2021-7-14)  Use jwt if exist
        $scope.taskMonitor = function (guid, jwt) {
            $scope.update_isRunningTask(true);              // 2.0.1.0 (2018-8-21)

            if (jwt) {
                $.connection.hub.qs = "jwt=" + jwt;
            } else {
                $.connection.hub.qs = "taskid=" + guid;
            }

            $.connection.hub.logging = ($scope.hub_logging != undefined) ? $scope.hub_logging : false;
            $.connection.hub.start();              
        };

        // ----------------------------------------------------------------------------------------------------------------------------------
        // Download file
        // 2.2.2.0 (2022-1-27)  Improper Neutralization of Script-Related HTML Tags in a Web Page (Basic XSS) (CWE ID80)
        $scope.clickDownloadFile = false;
        $scope.downloadFile = function (file) {
            $scope.clickDownloadFile = true;
            if ($scope.remove_files.indexOf(file) === -1) {         // record file to be removed after download
                $scope.remove_files.push(file);
            }
            /*_service.downloadFile(file, $scope.url.appPath, $scope.mvcController, $scope.tokenHeader);*/

            // 2.2.2.0 (2022-1-27)   Use downloadFileByToken as downloadFile is obsoleted.
            var url = $scope.mvcController + '/DownloadFile_GetToken';
            $http({
                method: 'POST',
                url: url,
                headers: $scope.tokenHeader,
                data: file
            })
                .then(function (response) {
                    var data = _service.parseDateFormat(response.data);
                    if (data.token) {
                        _service.downloadFileByToken($scope.url.appPath, $scope.mvcController, data.token);
                    } else {
                        _service.promptMessageBox(data);
                    }
                })
                .finally(function () {
                });
        };
       
        $scope.onCloseExportDialog = function (s, e) {
            if ($scope.export_dlg && $scope.export) {
                if (!$scope.clickDownloadFile) {
                    _service.promptMessageBox({
                        clickAction1: '',
                        clickOption1: null,                          
                        convert: true,
                        icon: 'warning',
                        title: $scope.export.title,
                        content: $scope.export.no_click_reminder,
                        button1: 'btn_OK',
                        style_btn1: ''
                    });
                } else {
                    $scope.export_dlg.hide();
                    $scope.removeDownloadFiles();           // Remove downloaded files
                }
            }
        };

        // Clear up export files which the user already downloaded.
        $scope.removeDownloadFiles = function () {
            if ($scope.remove_files.length > 0) {
                var params = { files: $scope.remove_files };
                var url = $scope.mvcController + "/RemoveDownloadFiles";
                $http({
                    url: url,
                    method: "POST",
                    data: params,
                    headers: $scope.tokenHeader
                })
              .then(function (response) {
                  // No need to handle response at this stage.
              })
               .finally(function () {
               
               });
            }
        };

        // ----------------------------------------------------------------------------------------------------------------------------------
        // Import File Handle

        // Upload file to ~/uploads folder

        $scope.processtype_importfile_key = null;
        $scope.title_importfile_error = null;
        $scope.urlImportFile = null;

        $scope.getImportParams = function (upload) {
            var params = {
                proc_id: $scope.proc_id,
                fileName: upload.fileName,          // 2.1.4.0 (2021-7-14)
               /* localFilePath: upload.localFilePath,*/
                data: $scope.event
            };
            return params;
        };

        $scope.update_tps_fail = function (tps) {
            if (tps) {
                $scope.tps = _service.parseDateFormat(tps);
                $scope.isRunning = false;
            }
        };

        $scope.proc_id = null;
        $scope.files = [];
        $scope.inputFile = null;
        $scope.uploaded = 0;
        $scope.totalsize = 0;

        // 1) Insert Process Log
        $scope.doUploadFile = function () {
            if ($scope.files) {
                if ($scope.files.length > 0) {
                    $scope.validateUploadFile();
                }
            }
        };

        // 2.1.4.0 (2021-7-23)      add token
        $scope.validateUploadFile = function () {
            // Validate File Name and File Size before upload
            var url = $scope.mvcController + "/ValidateUploadFile";
            var file = $scope.files[0];
            $http({
                method: 'POST',
                url: url,
                headers: $scope.tokenHeader,
                data: { msgTitle: $scope.title_importfile_error, fileName: file.name, fileSize: file.size }
            }).then(function (response) {
                var data = response.data;
                if (data.isOK) {
                    var jwt = null;
                    if (data.token)
                        jwt = data.token;
                    $scope.insertProcessLog(jwt);
                } else {
                    _service.promptMessageBox(data);
                }
            }, function (response) {

            });
        };

        // 2.1.4.0 (2021-7-23)      add token
        $scope.insertProcessLog = function (jwt) {
            $scope.proc_id = null;
            var data = {
                proctype_arg: $scope.processtype_importfile_key,
                status_arg: "IDX_PROCESSSTATUS_INPROGRESS",
                proc_path: $scope.files[0].name,
                processing_method: $scope.event.processingMethod
            };
            var url = $scope.mvcController + '/InsertProcessLog';       // 2.1.4.0 (2021-7-25)
            $http({
                method: 'POST',
                url: url,
                headers: $scope.tokenHeader,
                data: data
            }).then(function (response) {
                if ($scope.callback_InsertProcessLog(response.data)) {
                    $scope.uploadFile(jwt);
                }
            }, function (response) {

            });
        };

        // 2.1.4.0 (2021-7-23)      add token
        // 2.2.4.0 (2024-7-12)      Rename Request Header from .U_JWT to _u_jwt
        $scope.uploadFile = function (jwt) {
            if ($scope.files) {
                if ($scope.files.length > 0) {
                    // Start to update progress
                    $scope.isRunning = true;
                    $scope.isUploading = true;
                    $timeout($scope.updateProgress, 500);

                    var file = $scope.files[0];
                    var url = "api/uploadfile";
                    var method = 'POST';
                    var headers = [];
                    headers["__RequestVerificationToken"] = $scope.tokenHeader["__RequestVerificationToken"];
                    if (jwt) {
                        /*headers[".U_JWT"] = jwt;*/
                        headers["_u_jwt"] = jwt;            // 2.2.4.0 (2024-7-12)
                    }

                    // using ng-file-upload for uploading
                    Upload.upload({
                        url: url,
                        data: { file: file },
                        headers: headers
                    }).then(function (response) {
                        $scope.isUploading = false;     // Stop to update progress
                        $scope.resetFileInput();
                        $scope.callback_UploadFile_Success(response);

                    }, function (response) {
                        $scope.isRunning = false;
                        $scope.isUploading = false;        // Stop to update progress
                        $scope.resetFileInput();
                        $scope.callback_UploadFile_Fail(response);

                    }, function (event) {
                        $scope.uploaded = event.loaded;
                        $scope.totalsize = event.total;
                    });
                   
                }
            }
        }

        // 2) Upload file to ~/uploads folder
        $scope.callback_UploadFile_Success = function (response) {
            var data = response.data;
            if (data) {
                if (data.isOK) {
                    $scope.importFile(data);
                } else {
                    // 2.1.4.0 (2021-8-6)   Prompt Error
                    $scope.isRunning = false;
                    $scope.isUploading = false;        // Stop to update progress
                    $scope.resetTps();
                    $scope.resetFileInput();
                    var err = "msg_msg_UploadFileNotFound" + "|" + data.fileName;
                    _service.promptMessageBox({
                        clickAction1: '',
                        clickOption1: null,
                        convert: true,
                        icon: 'error',
                        title: $scope.title_importfile_error,
                        content: err,
                        button1: 'btn_OK',
                        style_btn1: ''
                    });

                }
            }
        };

        $scope.callback_UploadFile_Fail = function (response) {
            //var err = "msg_msg_Api_UploadFile_Error" + "|" + response.status + "|" + response.statusText + "|" + response.data.message;
            var err = response.data.message;        // 2.2.0.0 (2021-9-17)

            _service.promptMessageBox({
                clickAction1: '',
                clickOption1: null,                          // row id 
                convert: true,
                icon: 'error',
                title: $scope.title_importfile_error,
                content: err,
                button1: 'btn_OK',
                style_btn1: ''
            });
        };

        // 3) Import File
        $scope.importFile = function (upload) {

            //  Parameter ....
            var params = $scope.getImportParams(upload);

            $http({
                url: $scope.urlImportFile,
                method: "POST",
                headers: $scope.tokenHeader,
                data: params
            })
              .then(function (response) {
                  var data = response.data;
                  if (!data.isOK) {
                      _service.promptMessageBox(data);
                      $scope.update_isRunningTask(false);           // 2.1.4.0 (2021-8-4)
                      $scope.getProcessLog();
                      $scope.onTaskCompleted();
                      $scope.isRunning = false;   //  Unlock        // 2.1.4.0 (2021-8-4)
                      if (data.tps) {
                          $scope.update_tps_fail(data.tps);
                      }
                  } else {
                      // 2.1.4.0 (2021-7-14)
                      if (data.jwt) {
                          $scope.taskMonitor(null, data.jwt);
                          $scope.isRunning = true;
                      }
                      //if (data.guid) {
                      //    $scope.taskMonitor(data.guid);
                      //    $scope.isRunning = true;
                      //}
                  }

              })
              .finally(function (response) {
              });
        };

        // ----------------------------------------------------------------------------------------------------------------------------------
        // Select File from input type=file 
        // There is no ng-* for binding value fro input type=file and this is workaround solution

        // 2.1.5.0 (2021-8-18)
        $scope.validateFileExt = function (s) {
            var ret = true;
            if (s.files !== "undefined" && s.accept !== "undefined") {
                var exts = s.accept.split(',');
                if (exts.length > 0) {
                    var rej_files = [];
                    var len = s.files.length;
                    for (i = 0; i < len; ++i) {
                        var filename = s.files[i].name;
                        var ext = filename.split('.').pop();
                        if (ext !== filename) {
                            ext = '.' + ext;
                            var chk = exts.filter(function (x) { return x.toLowerCase() == ext.toLowerCase() });
                            if (chk.length == 0) {      // file extension not in list.
                                rej_files.push(filename);
                            }
                        }
                    }
                    if (rej_files.length > 0) {
                        ret = false;
                        $scope.resetFileInput();
                        var str = "";
                        rej_files.forEach(function (x) {
                            str = str + '<br>' + x;
                        });
                        var title = _service.loadResourceString('msg_title_UploadFile');
                        var msg = _service.stringFormat(_service.loadResourceString('msg_msg_UploadFile_NotAllow'), str);
                        $scope.$emit("messageBox:show",
                            {
                                icon: 'error',
                                title: title,
                                content: msg,
                                focusButton: "1",
                                button1: _service.loadResourceString('btn_OK'),
                                style_btn1: '',
                                button2: null,
                                style_btn2: ''
                            });
                    }
                }
            }
            return ret;
        };

         // 2.1.5.0 (2021-8-18)
        $scope.onSelectFile = function (s) {
            if (s.files !== "undefined") {
                var len = s.files.length;
                if (len > 0) {
                    if ($scope.validateFileExt(s)) {           
                        $scope.inputFile = s;
                        $scope.files = s.files;
                    }
                }
            }
        }

        // ----------------------------------------------------------------------------------------------------------------------------------
        // Upload file Progresss
        $scope.isUploading = false;
        $scope.updateProgress = function () {
            if ($scope.isUploading) {
                $scope.tps.progressDescription = _service.uploadSizeProgressMessage($scope.uploaded, $scope.totalsize);
                $scope.tps.percentage = $scope.uploaded * 100.0 / $scope.totalsize;
                $timeout($scope.updateProgress, 500);
            }
        }

        // ----------------------------------------------------------------------------------------------------------------------------------
        // Reset File Input
        $scope.resetFileInput = function () {
            $scope.files = [];
            if ($scope.inputFile != null) {
                $scope.inputFile.value = '';
            }
        };

        // ----------------------------------------------------------------------------------------------------------------------------------
        // Callback for Insert ProcessLog
        $scope.callback_InsertProcessLog = function (data, progressDesc) {

            var ret = true;

            if (!data.isOK) {
                _service.promptMessageBox(data);
                ret = false;
            } else {
                $scope.proc_id = data.log.ProcessLogId;
                $scope.tps.startTime = _service.parseDateFormat(data.log.ProcessStart);
                $scope.tps.processStatus = _service.loadResourceString("status_InProgress");
                $scope.tps.progressDescription = progressDesc;
                $scope.tps.percentage = 0;
            }

            return ret;
        };

        // ----------------------------------------------------------------------------------------------------------------------------------
        //  TPS
        $scope.tps = {
            billingStatus: 0,
            startTime: null,
            processStatus: null,
            progressDescription: null,
            percentage: 0
        }

        $scope.getPercentage = function () {
            return ($scope.tps.percentage).toFixed(2);
        };

        $scope.resetTps = function () {
            $scope.clickDownloadFile = false;
            $scope.remove_files = [];
            $scope.tps.startTime = _service.loadResourceString("lbl_NA");
            $scope.tps.processStatus = _service.loadResourceString("lbl_NA");
            $scope.tps.progressDescription = null;
            $scope.tps.percentage = 0;
            $scope.tps.billingStatus = 0;
        };

        $scope.initCheckRunningTask = function () {

            $scope.resetTps();
            if ($scope.running_task) {
                // Continue to running existing task
                $scope.prepareContinueRunTask();
                /*$scope.taskMonitor($scope.running_task.guid);*/
                $scope.taskMonitor(null, $scope.running_task.jwt);      // 2.1.4.0 (2021-7-14)
                $scope.isRunning = true;

            } 

        };
        
        $scope.prepareContinueRunTask = function () {
            // This should be overriden by devired controller. 
        }
        
        // ----------------------------------------------------------------------------------------------------------------------------------------
        // Watch $scope.export (any Export File ready for download from Server)
        $scope.checkRecoveryExportFile = function () {
            $timeout(function () {
                if ($scope.export_dlg && $scope.export) {
                    $scope.export_dlg.show(false);
                    $scope.export_dlg.invalidate(false);
                } else {
                    $scope.checkPromptInitMsg();                 // 1.9.3.0 (2018-5-30)  Workaround
                }
            }, 2000);
        };

        // -----------------------------------------------------------------------------------------------------------------------------------------
        // Check Prompt Init Msg  
        // 1.9.3.0 (2018-5-30)
        $scope.checkPromptInitMsg = function () {
            if (!$scope.isRunning) {
                $scope.promptInitMsg();                 // 1.9.3.0 (2018-5-30)  Workaround
            }
        };


        // -------------------------------------------------------------------------------------------------------------------------------
        // 2.1.5.0 (2021-9-1)   for example, $scope.LocHrefWithToken('id=1', 'Policy')
        // 2.2.2.0 (2022-1-22)  URL Redirection to Untrusted Site ('Open Redirect') (CWE ID 601)
        // 2.2.2.0 (2022-1-25)  Improper Neutralization of Script-Related HTML Tags in a Web Page (Basic XSS) (CWE ID 80)
        $scope.LocHrefWithToken = function (qs, controller) {
            $('html, body').css("cursor", "wait");      // 1.9.7.0 (2018-7-27)

            var url = controller + "/GetToken";
 
            // Save Data
            $http({
                method: 'POST',
                url: url,
                headers: $scope.tokenHeader
            }).then(function (response) {
                $('html, body').css("cursor", "auto");  // 1.9.7.0 (2018-7-27)

                var data = response.data;
                if (data.token) {

                    var url = "";
                   

                    // 2.2.2.0 (2022-1-25)  Improper Neutralization of Script-Related HTML Tags in a Web Page (Basic XSS) (CWE ID 80)
                    if (qs) {
                        url = _service.sanitizedURL(encodeURI($scope.url.appPath + controller + "?" + qs + "&t=") + encodeURIComponent(data.token));
                    } else {
                        url = _service.sanitizedURL(encodeURI($scope.url.appPath + controller + "?t=") + encodeURIComponent(data.token));
                    }

                    // 2.2.2.0 (2022-1-22)  URL Redirection to Untrusted Site ('Open Redirect') (CWE ID 601)
                    if (_service.isRelativeURL(url))
                        window.location.href = url;

                }

            }, function (response) {
                $('html, body').css("cursor", "auto");  // 1.9.7.0 (2018-7-27)
            });

        }


    }]);
