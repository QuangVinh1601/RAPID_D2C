
app.controller('baseCtrlAttachment', ['Upload', '$timeout', '$controller', '$scope', '$http', '$compile', '_enum', '_service',
    function (Upload, $timeout, $controller, $scope, $http, $compile, _enum, _service) {
        $controller('baseCtrlSubDataGrid', { $scope: $scope });


        // -----------------------------------------------------------------------------------------------
        // Local Controller Scope Variables


        $scope.isUploadFile = false;
        $scope.localFilePath = [];          // 2.0.8.0 (2019-7-11)   List of Uploaded File by ng-file-upload
        $scope.files = null;                // 2.0.8.0 (2019-7-10)   Use Wijmo CollectionView
        $scope.curfile = null;              // 2.0.8.0 (2019-7-10)
        $scope.totalfile = null;            // 2.0.8.0 (2019-7-10)
        $scope.uploaded = 0;
        $scope.totalsize = 0;
        $scope.uploadFileStatus = "";
               

        // ----------------------------------------------------------------------------------------------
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
                        var msg =_service.stringFormat(_service.loadResourceString('msg_msg_UploadFile_NotAllow'), str);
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

     

        // Single File Mode
        $scope.onSelectFile = function (s) {
            if (s.files !== 'undefined' && typeof $scope.files.items !== "undefined") {
                var len = s.files.length;
                if (len > 0) {
                    if ($scope.validateFileExt(s)) {            // 2.1.5.0 (2021-8-18)
                        $scope.files.items.length = 0;          // Empty $scope.files
                        $scope.files.items.push(s.files[0]);    // Push first file into $scope.files
                        if (typeof $scope.files.refresh !== "undefined")                      // 1.9.3.0 (2018-5-30)
                            $scope.files.refresh();
                    }
                }
            }
        };

        // Multi File Mode
        $scope.onSelectFiles = function (s) {
            if (s.files !== 'undefined' && typeof $scope.files.items !== "undefined") {
                var len = s.files.length;
                if (len > 0) {
                    if ($scope.validateFileExt(s)) {                                          // 2.1.5.0 (2021-8-18)
                        for (i = 0; i < len; ++i) {
                            $scope.files.items.push(s.files[i]);
                        }
                        if (typeof $scope.files.refresh !== "undefined")                      // 1.9.3.0 (2018-5-30)
                            $scope.files.refresh();
                    }
                }
            }
        };

        // Remove File in List
        $scope.onRemoveFile = function (file) {
            if (file && typeof $scope.files.items !== "undefined") {
                var i = $scope.files.items.indexOf(file);
                if (i > -1) {
                    $scope.files.items.splice(i, 1);
                    if (typeof $scope.files.refresh !== "undefined")                  // 1.9.3.0 (2018-5-30)
                        $scope.files.refresh();
                }
            }
        };



        // ===============================================================================================
        // OVERRIDE BASE CONTROLLER FUNCTION

        // -----------------------------------------------------------------------------------------------
        // ItemFormatter
        $scope.dgItemFormatter = function (panel, r, c, cell) {
            // FileName has hyperlink.
            if (panel.cellType == wijmo.grid.CellType.Cell) {
                var col = panel.columns[c];
                if (col._binding != undefined) {
                    if (col._binding._path == 'FileName') {
                        var def = $scope.partial_att.dgc.filter(function (x) { return x.binding == 'FileName' });
                        if (def[0]) {
                            if (def[0].href == true) {

                                var rec = $scope.cvAttachment._view[r];
                                var id = rec[$scope.index_key];

                                cell.innerHTML = "<div><a ng-click='onFileNameClick(" + id + ")'>" + cell.innerHTML + "</a></div>";
                                $compile(cell)($scope);   // link element to $scope and then ng-click will work.   
                            }
                        }
                    }

                }
            }
        };

        // 2.1.0.0 (2020-9-8)   Change to Use DownloadFileByToken
        // 2.1.1.0 (2020-9-22)  Add AttachmentNotAllowDL flag
        $scope.onFileNameClick = function (id) {
            if ($scope.isAllowDownload() == true) {
                $scope.downloadAttachment(id);
            } else {
                $scope.$emit("messageBox:show",
                {
                    convert: true,
                    icon: 'error',
                    title: 'msg_title_AttachmentFile',
                    content: 'msg_msg_AttachmentNotAllowDL',
                    button1: 'btn_OK',
                    style_btn1: ''
                });
            }
        };

        $scope.isAllowDownload = function () {
            var ret = true;
            if ($scope.syscfg.att_not_dl !== undefined) {
                ret = !$scope.syscfg.att_not_dl;
            }
            return ret;
        };


        $scope.downloadAttachment = function (id) {
            var url = $scope.mvcController + '/DownloadAndDecryptFile_GetToken';
            var data = { id: id };
            $http({
                method: 'POST',
                url: url,
                headers: $scope.tokenHeader,
                data: data
            })
            .then(function (response) {
                var data = _service.parseDateFormat(response.data);
                if (data.token) {
                    _service.downloadAttachmentFileByToken($scope.url.appPath, $scope.mvcController, data.token);
                } else {
                    _service.promptMessageBox(data);
                }
            })
             .finally(function () {
             });
        };

        // ------------------------------------------------------------------------------------------------
        // Request Add New
        $scope.requestAddNew = function () {
            $scope.resetFileInput();           
            $scope.doRequestAddNew();
        };

        // 2.0.8.0 (2019-7-10)   Use Wijmo CollectionView
        $scope.resetFileInput = function() {
            $scope.files = new wijmo.collections.CollectionView();
            if (typeof $scope.files.refresh !== "undefined")                      // 1.9.3.0 (2018-5-30)
                $scope.files.refresh();
        };

        // ConfirmAddNew
        $scope.confirmAddNew = function () {
            $scope.validateAddNew();
        };

        // 1) Validate AddNew
        $scope.validateAddNew = function () {
            // Check whenever there is a file selected.
            if (typeof $scope.files.items !== "undefined") {
                if ($scope.files.items.length == 0) {
                    _service.promptMessageBox({
                        convert: true,
                        icon: 'warning',
                        title: $scope.titleInvalid,
                        content: 'msg_msg_NullFileName',
                        button1: 'btn_OK',
                        style_btn1: ''
                    });
                } else {
                    $scope.uploadFile();
                }
            }
        };

        // 2) Upload file to ~/uploads folder
        $scope.uploadFile = function() {
            if (typeof $scope.files.items !== "undefined") {
                var len = $scope.files.items.length;
                if (len > 0) {

                    // Validate File Name and File Size before upload
                    var url = $scope.mvcController;
                    var data = null;

                    if ($scope.syscfg.att_multi_file) {
                        url += "/ValidateUploadFiles";
                        var files = [];
                        for (i = 0; i < len; ++i) {
                            files.push({
                                name: $scope.files.items[i].name,
                                size: $scope.files.items[i].size
                            });
                        }
                        data = {
                            msgTitle: $scope.titleAddNew,
                            files: files
                        };
                    } else {
                        url += "/ValidateUploadFile";

                        data = {
                            msgTitle: $scope.titleAddNew,
                            fileName: $scope.files.items[0].name,
                            fileSize: $scope.files.items[0].size
                        };
                    }

                    $http({
                        method: 'POST',
                        url: url,
                        headers: $scope.tokenHeader,
                        data: data
                    }).then(function (response) {
                        var data = response.data;
                        if (data.isOK) {            // 2.1.4.0 (2021-7-22)
                            var jwt = null;
                            if (data.token)
                                jwt = data.token;
                            $scope.doUploadFile(jwt);
                        } else {
                            _service.promptMessageBox(data);
                        }
                    }, function (response) {

                    });
                }
            }
        };

        // 2.1.4.0 (2021-7-22)  add token
        $scope.doUploadFile = function(jwt) {
            if (typeof $scope.files.items !== "undefined") {
                $scope.localFilePath = [];        // Reset List of Uploaded file
                if ($scope.syscfg.att_multi_file) {
                    $scope.ngFileUpload($scope.files.items[0], 1, $scope.files.items.length, jwt);   // Upload First One
                } else {
                    $scope.ngFileUpload($scope.files.items[0], 1, 1, jwt);
                }
            }
        };

        // 2.0.8.0 (2019-7-10)
        // 2.1.3.0 (2021-7-8)       Pen Test fix: File Path Traversal
        // 2.1.4.0 (2021-7-22)      add token
        // 2.2.4.0 (2024-7-12)      REQUEST HEADER from .U_JWT to _u_jwt
        $scope.ngFileUpload = function (file, cur, total, jwt) {

            $scope.isUploadFile = true;  // Start to update progress
            $timeout(UpdateProgress, 500);

            var url = "api/uploadfile";
            var method = 'POST';
            var headers = [];
            headers["__RequestVerificationToken"] = $scope.tokenHeader["__RequestVerificationToken"];
            if (jwt) {
                /*headers[".U_JWT"] = jwt;*/
                headers["_u_jwt"] = jwt;      // 2.2.4.0 (2024-7-12)
            }

            var data = {
                file: file,
            };

            // using ng-file-upload for uploading
            Upload.upload({
                url: url,
                data: data,
                headers: headers
            }).then(function (response) {
                $scope.isUploadFile = false;                    // Stop to update progress
                var data = response.data;
                if (data) {
                    if (data.isOK) {
                        // 2.1.3.0 (2021-7-8)
                        if (data.fileName)
                            $scope.localFilePath.push(data.fileName);

                        // Insert Attachment until all files uploaded to Web Server
                        if (cur < $scope.files.items.length) {
                            $scope.ngFileUpload($scope.files.items[cur], cur + 1, $scope.files.items.length);
                        }
                        else {
                            $scope.addNew();
                        }

                    } else {
                        // 2.1.4.0 (2021-8-6)   Prompt Error
                        var err = "msg_msg_UploadFileNotFound" + "|" + data.fileName;
                        _service.promptMessageBox({
                            clickAction1: '',
                            clickOption1: null,
                            convert: true,
                            icon: 'error',
                            title: $scope.titleAddNew,
                            content: err,
                            button1: 'btn_OK',
                            style_btn1: ''
                        });
                    }
                }


            }, function (response) {
                $scope.isUploadFile = false;                    // Stop to update progress
                $scope.callback_UploadFileErr(response);        // 2.0.8.0 (2019-7-10)
            }, function (event) {

                $scope.uploaded = event.loaded;
                $scope.totalsize = event.total;

                if ($scope.syscfg.att_multi_file) {
                    $scope.curfile = cur;                       // 2.0.8.0 (2019-7-10)
                    $scope.totalfile = total;                   // 2.0.8.0 (2019-7-10)
                }
            });
        };

        // 2.0.8.0 (2019-7-10)
        $scope.callback_UploadFileErr = function (response) {
            /* var err = "msg_msg_Api_UploadFile_Error" + "|" + response.status + "|" + response.statusText + "|" + response.data.message;*/
            var err = response.data.message;        // 2.2.0.0 (2021-9-17)
            _service.promptMessageBox({
                clickAction1: '',
                clickOption1: null,                         
                convert: true,
                icon: 'error',
                title: $scope.titleAddNew,
                content: err,
                button1: 'btn_OK',
                style_btn1: ''
            });
        };


        // --------------------------------------------------------------------------------------------------------------
        // Upload file Progresss
        var UpdateProgress = function () {
            if ($scope.isUploadFile) {
                if ($scope.syscfg.att_multi_file) {
                    $scope.uploadFileStatus = _service.uploadSizeProgressMessage($scope.uploaded, $scope.totalsize, $scope.curfile, $scope.totalfile);
                } else {
                    $scope.uploadFileStatus = _service.uploadSizeProgressMessage($scope.uploaded, $scope.totalsize);
                }
                $timeout(UpdateProgress, 500);
            } else {
                $scope.uploadFileStatus = "";
            }
        }


        // 3) AddNew and then encrypt file and save to ServerAttFilePath
        $scope.addNew = function() {

            //console.log($scope.localFilePath);

            $scope.isUploadFile = true;

            var rec1 = _service.encryptRecordFields($scope.SubSelected);        // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection
            var rec2 = [{ key: 'local_path', values: $scope.localFilePath }];

            $http({
                method: 'POST',
                url: $scope.urlAddNew,
                headers: $scope.tokenHeader,
                data: { rec1: rec1, rec2: rec2 }
            }).then(function (response) {
                $scope.isUploadFile = false;
                $scope.callback_Action(response.data);      // From Base Controller
            }, function (response) {
                $scope.isUploadFile = false;
            });
        };

        // ---------------------------------------------------------------------------------------------------
        //  Update
        $scope.confirmUpdate = function () {
            var rec1 = _service.encryptRecordFields($scope.SubSelected);        // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection
            var rec2 = null;
            var url = $scope.urlUpdate;
            $http({
                method: 'POST',
                url: url,
                headers: $scope.tokenHeader,
                data: { rec1: rec1, rec2: rec2 }
            }).then(function (response) {
                $scope.callback_Action(response.data);      // From Base Controller
            }, function (response) {

            });
        };

        // ------------------------------------------------------------------------------------------------------
        // Delete
        $scope.requestDelete = function (e) {
            if (e > -1) {
                $scope.operMode = _enum.CRUD.Delete;
                var cv = $scope[$scope.cvItemsName];
                $scope.SubSelected = cv.items[e];
                var data = _service.encryptRecordFields($scope.SubSelected);        // 2.1.5.0 (2021-9-8)    AppScan Fix: Unencrypted Connection
                $http({
                    method: 'POST',
                    url: $scope.urlDelete,
                    headers: $scope.tokenHeader,
                    data: data
                }).then(function (response) {
                    $scope.callback_Action(response.data);
                }, function (response) {

                });
            }
        };

    }]);