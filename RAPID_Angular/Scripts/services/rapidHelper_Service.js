//var app = angular.module('app');

app.service('_service',  [ '$rootScope','$http', '$q', '$filter', '_enum', '_widget_config', function ($rootScope, $http, $q, $filter, _enum, _widget_config) {
  
    // 1.9.4.0 (2018-5-31)  Bug fix : collectionView use "items" instead of "sourceCollection"

    //-------------------------------------------------------------------------------------------------------------------
    // parse date text in ISO or MSAjax into Date() format

    // Reference: https://weblog.west-wind.com/posts/2014/Jan/06/JavaScript-JSON-Date-Parsing-and-real-Dates

    this.parseDateFormat = function (data) {
        return ParseDateFormat(data);
    };
    function ParseDateFormat(data) {

        var reISO = /^(\d{4})-(\d{2})-(\d{2})T(\d{2}):(\d{2}):(\d{2}(?:\.\d*))(?:Z|(\+|-)([\d|:]*))?$/;
        var reMsAjax = /^\/Date\((d|-|.*)\)[\/|\\]$/;

       

        // data array -> text
        // text -> parse date text in ISO or MSAjax into Date() format
        var txt = JSON.stringify(data);
        return JSON.parse(txt, function (key, value) {
            // first, just make sure the property is a string:
            if (typeof value === 'string') {
                // then, use regex to see if it's an ISO-formatted string
                var a = reISO.exec(value);
                if (a) {
                    // if so, Date() can parse it:
                    return new Date(value);
                }
                // otherwise, see if it's a wacky Microsoft-format string:
                a = reMsAjax.exec(value);
                if (a) {
                    // and perform some jujitsu to make use of it:
                    var b = a[1].split(/[-+,.]/);
                    return new Date(b[0] ? +b[0] : 0 - +b[1]);
                }
                // here, you could insert any additional tests and parse instructions you like, for other date syntaxes...
            }
            // important: you need to return any values you're not parsing, or they die...
            return value;
        });
    }

    // 2.1.5.0 (2021-9-10)
    this.decryptText = function (text) {
        return DecryptText(text);
    }
    function DecryptText(text) {
        var ret = text;
        if (text) {
            ret = CryptoJS.AES.decrypt(text, _widget_config.secret).toString(CryptoJS.enc.Utf8);
        }
        return ret;
    }


    // 2.1.5.0 (2021-8-29)   Update original data
    this.decryptFields = function (data) {
        DecryptFields(data);
    };
    function DecryptFields(data)
    {
        if (_widget_config && Array.isArray(data)) {
            try {
                if (_widget_config.secret && _widget_config.enc_fields) {
                    if (_widget_config.enc_fields.length > 0) {
                        var l, field, len, enc, decrypted;
                        data.forEach(function (rec) {
                            var lst = Object.keys(rec).filter(function (x) {
                                return _widget_config.enc_fields.indexOf(x) > -1;
                            });

                            len = lst.length;
                            for (l = 0; l < len; ++l) {
                                field = lst[l];
                                enc = rec[field];
                                if (enc) {
                                    decrypted = CryptoJS.AES.decrypt(enc, _widget_config.secret);
                                    rec[field] = decrypted.toString(CryptoJS.enc.Utf8);
                                }
                            }

                            // Recursive Handle  (for SalesUpload Record)
                            if (typeof rec._children !== "undefined") {
                                if (Array.isArray(rec._children)) {
                                    DecryptFields(rec._children);
                                }
                            }

                        });
                    }
                }
            } catch (error) {
                if (_widget_config.is_debug)
                    console.log(error);
            }
        }
    }

    // 2.1.5.0 (2021-9-8)  for record (return)
    this.decryptRecordFields = function (rec) {
        return DecryptRecordFields(rec);
    }
    function DecryptRecordFields(rec) {
        var data = Clone(rec);
        if (_widget_config && data) {
            try {
                if (_widget_config.secret && _widget_config.enc_fields) {
                    if (_widget_config.enc_fields.length > 0) {
                        var l, field, len, text, decrypted;
                        var lst = Object.keys(data).filter(function (x) {
                            return _widget_config.enc_fields.indexOf(x) > -1;
                        });

                        len = lst.length;
                        for (l = 0; l < len; ++l) {
                            field = lst[l];
                            text = data[field];
                            if (text) {
                                decrypted = CryptoJS.AES.decrypt(text, _widget_config.secret);
                                data[field] = decrypted.toString(CryptoJS.enc.Utf8);
                            }
                        }
                    }
                }
            } catch (error) {
                if (_widget_config.is_debug)
                    console.log(error);
            }
        }
        return data;
    }

    // 2.1.5.0 (2021-9-8)  for record  (return)
    this.encryptRecordFields = function (rec) {
        return EncryptRecordFields(rec);
    }
    function EncryptRecordFields(rec) {
        var data = Clone(rec);
        if (_widget_config && data) {
            try {
                if (_widget_config.secret && _widget_config.enc_fields) {
                    if (_widget_config.enc_fields.length > 0) {
                        var l, field, len, text, encrypted;
                        var lst = Object.keys(data).filter(function (x) {
                            return _widget_config.enc_fields.indexOf(x) > -1;
                        });

                        len = lst.length;
                        for (l = 0; l < len; ++l) {
                            field = lst[l];
                            text = data[field];
                            if (text) {
                                encrypted = CryptoJS.AES.encrypt(text, _widget_config.secret);
                                data[field] = encrypted.toString();
                            }
                        }
                    }
                }
            } catch (error) {
                if (_widget_config.is_debug)
                    console.log(error);
            }
        }
        return data;
    }
    
    // 2.1.5.0 (2021-9-8)  for record lst  (return)
    this.encryptRecordFieldsList = function (lst) {
        return EncryptRecordFieldsList(lst);
    }
    function EncryptRecordFieldsList(lst) {
        var data = Clone(lst);
        try {
            if (_widget_config && data) {
                if (_widget_config.secret && _widget_config.enc_fields) {
                    if (_widget_config.enc_fields.length > 0) {
                        var l, field, len, text, encrypted;

                        data.forEach(function (rec) {
                            var lst = Object.keys(rec).filter(function (x) {
                                return _widget_config.enc_fields.indexOf(x) > -1;
                            });

                            len = lst.length;
                            for (l = 0; l < len; ++l) {
                                field = lst[l];
                                text = rec[field];
                                if (text) {
                                    encrypted = CryptoJS.AES.encrypt(text, _widget_config.secret);
                                    rec[field] = encrypted.toString();
                                }
                            }
                        });
                    }
                }
            }
        } catch (error) {
            if (_widget_config.is_debug)
                console.log(error);
        }
        
        return data;
    }


    //-------------------------------------------------------------------------------------------------------------------
    // FormatDate : ShortDate Format as Server
    this.formatDate = function (date, isParam) {

        var result = "";

        var bServerFormat = true;

        if (isParam != undefined)
            bServerFormat = !isParam;

        bServerFormat = bServerFormat && (_widget_config.timezone != undefined && _widget_config.shortdate_fmt != undefined);


        if (bServerFormat) {
            result = $filter('date')(date, _widget_config.shortdate_fmt, _widget_config.timezone);   // use angularjs filter to convert date string
        } else {

            // 1.9.7.0 (2018-7-20)  Fix issue due to different time zone between server and client
            if (_widget_config.timezone != undefined) {
                result = $filter('date')(date, 'yyyy-MM-dd', _widget_config.timezone);   // use angularjs filter to convert date string
            } else {
                // This one don't know Server's Time Zone and then format date as client's time zone

                var year = date.getFullYear();

                var month = (1 + date.getMonth()).toString();
                month = month.length > 1 ? month : '0' + month;

                var day = date.getDate().toString();
                day = day.length > 1 ? day : '0' + day;

                result = year + '-' + month + '-' + day;
            }

          
        }
        return result;

    };

    //-------------------------------------------------------------------------------------------------------------------
    // Check whenever input array contains specified object
    this.contains = function (arr, obj) {
        var stringifiedObj = JSON.stringify(obj)
        return arr.some(function (item) {
            return JSON.stringify(item) === stringifiedObj;
        });
    }

    //-------------------------------------------------------------------------------------------------------------------
    // asynchrous style to get data from controller
    // 2.1.5.0 (2021-8-16)  Change POST and data
    this.ajax = function (method, appPath, controller, action, tokenHeader, params) {
        var url =  appPath + controller + "/" + action;
        var defer = $q.defer();

      //  params = null;  // TEST

        $http({
            url: url,
            method: "POST",          // 2.1.5.0 (2021-8-16)
            data: params,           // 2.1.5.0 (2021-8-16)
            headers: tokenHeader
        }).then(
            function (response) {
                defer.resolve(response.data);
            },
            function (response) { 
                defer.reject(response);
                $('html, body').css("cursor", "auto");      // 1.9.7.0 (2018-7-27)
        });
        return defer.promise;
    };

    //-------------------------------------------------------------------------------------------------------------------
    // Download Attachment file from MVC
    this.downloadAttachmentFile = function(id, appPath, controller, tokenHeader) {

        var url =  appPath + controller + '/DownloadAndDecryptFile/' + id;
        DownloadFile(null, url, tokenHeader);

    }

    // ------------------------------------------------------------------------------------------------------------------
    // 2.1.0.0 (2020-9-8)   Download Attachment File verfity with JWT
    // 2.2.2.0 (2022-1-27)  Improper Neutralization of Script-Related HTML Tags in a Web Page (Basic XSS) (CWE ID80)
    this.downloadAttachmentFileByToken = function (appPath, controller, token) {

        // 2.2.2.0 (2022-1-27)
        // We need to dynamic url for downloading file which we cannot hardcode href with fix url.
        // We can only make fix anchor tag (i.e. not use document.createElement() and document.body.appendChild() to create dynamic anchor.)  
        // and sanitize dynamic url which may not be perfect solution.
        var dl = document.getElementById('rapid-dl');
        if (dl) {
            var url = sanitizeUrl(encodeURI(appPath + controller + '/DownloadAndDecryptFile_ByToken?token=' + token));
            dl.href = url;
            dl.click();
        }

//        var url = encodeURI(appPath + controller + '/DownloadAndDecryptFile_ByToken?token=' + token);
//        var link = document.createElement('a');
//        document.body.appendChild(link);
//        link.setAttribute("type", "hidden");
//        link.setAttribute("target", "_self");
////        link.setAttribute("download", "download");
//        link.href = url;
//        link.click();
//        setTimeout(function () {
//           document.body.removeChild(link);
//        }, 1000);
    }

    // -----------------------------------------------------------------------------------------------------------------
    // Download File from MVC
    // 2.2.2.0 (2022-1-27)  Improper Neutralization of Script-Related HTML Tags in a Web Page (Basic XSS) (CWE ID80)
    //
    // This function is OBSOLETED.
    //
    //this.downloadFile = function (file, appPath, controller, tokenHeader) {

    //    var url = appPath + controller + '/DownloadFile';
    //    var data = { file: file };
    //    DownloadFile(data, url, tokenHeader);

    //}

    //// 1.9.7.0 (2018-7-23)
    //// Wrap up as function that it is shared with downloadFile and downloadAttachmentFile
    //function DownloadFile(data, url, tokenHeader) {
    //    $http({
    //        method: 'POST',
    //        responseType: 'blob',
    //        url: url,
    //        headers: tokenHeader,
    //        data: data
    //    }).then(function (response) {
    //        if (response.status == 200) {
    //            var contentType = response.headers('Content-Type');
    //            if (contentType == 'application/octet-stream') {
    //                var blob = response.data;
    //                var filename = "";
    //                var disposition = response.headers('Content-Disposition');
    //                if (disposition && disposition.indexOf('attachment') !== -1) {
    //                    var filenameRegex = /filename[^;=\n]*=((['"]).*?\2|[^;\n]*)/;
    //                    var matches = filenameRegex.exec(disposition);
    //                    if (matches != null && matches[1]) {
    //                        filename = matches[1].replace(/['"]/g, '');
    //                    }
    //                }


    //                if (window.navigator.msSaveOrOpenBlob) {
    //                    try {
    //                        // for IE
    //                        window.navigator.msSaveOrOpenBlob(blob, filename);
    //                    } catch (err) {
    //                        console.log(err);
    //                    }

    //                }
    //                else {
    //                    // for other browser (Edge, Chrome, Firefox)...
    //                    var link = document.createElement('a');
    //                    document.body.appendChild(link);                // For Firefox, it must create href link that is added in DOM explicitly.
    //                    link.setAttribute("type", "hidden");
    //                    link.href = window.URL.createObjectURL(blob);
    //                    link.download = filename;
    //                    link.click();
    //                }
    //            }
    //        }


    //    }, function (response) {
    //        if (response.status == 404) { // 
    //            PromptMessageBox(
    //                {
    //                    convert: true,
    //                    title: 'msg_title_DownloadFile',
    //                    content: response.statusText,
    //                    button1: 'btn_OK',
    //                    style_btn1: ''
    //                }
    //            );

    //        }
    //    });

    //};


    // ------------------------------------------------------------------------------------------------------------------
    // 2.1.0.0 (2020-9-8)   Download File verfity with JWT
    // 2.2.2.0 (2022-1-27)  Improper Neutralization of Script-Related HTML Tags in a Web Page (Basic XSS) (CWE ID80)
    this.downloadFileByToken = function (appPath, controller, token) {

        // 2.2.2.0 (2022-1-27)
        // We need to dynamic url for downloading file which we cannot hardcode href with fix url.
        // We can only make fix anchor tag (i.e. not use document.createElement() and document.body.appendChild() to create dynamic anchor.)  
        // and sanitize dynamic url which may not be perfect solution.
        var dl = document.getElementById('rapid-dl');
        if (dl) {
            var url = sanitizeUrl(encodeURI(appPath + controller + '/DownloadFile_ByToken?token=' + token));
            dl.href = url;
            dl.click();
        }


      //  var url = encodeURI(appPath + controller + '/DownloadFile_ByToken?token=' + token);
      //  var link = document.createElement('a');
      //  document.body.appendChild(link);
      //  link.setAttribute("type", "hidden");
      //  link.setAttribute("target", "_self");
      //  link.setAttribute("download", "true");
      //  link.href = url;
      ////  link.download = url;
      //  link.click();
      //  setTimeout(function () {
      //      document.body.removeChild(link);
      //      //link.remove();
      //  }, 1000);
    }

   


    //-------------------------------------------------------------------------------------------------------------------
    // Calling  Parent Confirm.dialog
    this.promptMessageBox = function(data) {
        PromptMessageBox(data);
    }
    function PromptMessageBox(data)
    {
        // Calling  Parent Confirm.dialog
        var button2 = null;
      //  var style_btn2 = { display: "none" };
        if (data.button2) {
            button2 = data.button2;
          //  style_btn2 = '';
        }


        // Click Action2
        var clickAction2 = '';
        if (data.clickAction2) {
            clickAction2 = data.clickAction2;
        }
        var clickOption2 = null;
        if (data.clickOption2) {
            clickOption2 = data.clickOption2;
        }


        // Convert Resource String
        var convert = false;
        if (data.convert) {
            convert = data.convert;
        }

        // Icon
        var icon = 'warning';
        if (data.icon) {
            icon = data.icon;
        }

        // 2.0.2.0 (2018-11-15)  focusButton
        var focusButton = "1";
        if (data.focusButton) {
            focusButton = data.focusButton;
        }

        // 2.1.2.0 (2021-3-25)
        var htmlcodeconvert = true;
        if (typeof data.htmlcodeconvert !== "undefined" ) {
            htmlcodeconvert = data.htmlcodeconvert;
        }

        $rootScope.$broadcast("messageBox:show",
        {
            clickAction1: data.clickAction1,                 // 
            clickOption1: data.clickOption1,
            clickAction2: clickAction2,
            clickOption2: clickOption2,
            convert: convert,
            htmlcodeconvert: htmlcodeconvert,       // 2.1.2.0 (2021-3-25)
            icon: icon,
            focusButton: focusButton,               // 2.0.2.0 (2018-11-15)
            title: data.title,
            content: data.content,
            button1: data.button1,
            button2: button2,
            style_btn1: '',                         // optional
            style_btn2: ''                          // optional
        });
    }
     
    //-------------------------------------------------------------------------------------------------------------------
    // Update Master DataGrid record which is currently selected (highlighted).
    // 2.0.8.0 (2019-7-31)  Bugfix
    // 2.1.3.0 (2021-4-27)  Add Call getDetailsData()
    this.updateMasterSelected = function (scope, parent, data) {
        if (data) {
            if (parent) {                               // Parent should be main datagrid
                if (parent.cvPaging) {
                    if (parent.cvPaging.sourceCollection.length > 0) {
                        var index = parent.cvPaging.sourceCollection.indexOf(parent.Selected);
                        if (index > -1) {
                            scope.watchSelected = false;       // Pause $watch for $scope.Selected
                            parent.watchSelected = false;
                            parent.Selected = ParseDateFormat(data);             // Update record

                            if (typeof parent.getDetailsData !== "undefined") {                     // 2.1.3.0 (2021-4-27) 
                                parent.getDetailsData(parent.Selected);
                            }

                            parent.cvPaging.sourceCollection[index] = parent.Selected;
                            //parent.cvPaging.sourceCollection[index] = ParseDateFormat(data);
                            if (typeof parent.cvPaging.refresh !== "undefined")                      // 1.9.3.0 (2018-5-30)
                                parent.cvPaging.refresh();
                            // parent.$apply();
                        }
                    }
                }
            }
        }
    };

    //-------------------------------------------------------------------------------------------------------------------
    // Set InitStage for subItem
    this.initStage = function (scope, parent) {

        // Unlock Screen elements (MainDataGrid, Tabs)
        if (parent) {
            parent.$parent.lockScreen = false;
        }

        if (scope) {

            scope.editItem = {
                oldVal: null,
                options: []
            };

            scope.isEnabled = {
                confirm: false,
                cancel: false
            };

            scope.operMode = _enum.CRUD.Read;
        }


    };

    //-------------------------------------------------------------------------------------------------------------------
    // grid: flexGrid 
    // cv: CollectionView
    // option: Field as index for example, Contact: field= ContactId, value= ..
    // select:
    this.selectGridRecordByIdx = function(grid, cv, option, selected){
    
        if (cv != undefined) {
            var data = cv._pgView;

            // Select the first record if option is undefined. 
            // Otherwise, search selected record based on id and field name.
            if (data.length > 0) {
                var index = 0
                if (option) {
                    if ((option["field"] != undefined) && (option["id"] != undefined)) {
                        var new_index = FindIndex(data, option.field, option.id);
                        if (new_index != null)
                            index = new_index;
                    }
                }

                if (selected != undefined)
                    selected = data[index];

                if (index > -1 && cv != undefined && grid != undefined) {
                    if (typeof cv.moveCurrentToPosition !== "undefined")                      // 1.9.3.0 (2018-5-30)
                        cv.moveCurrentToPosition(index);
                    if (typeof cv.refresh !== "undefined")                      // 1.9.3.0 (2018-5-30)
                        cv.refresh();
                    if (grid) {
                        grid.focus();
                        grid.scrollIntoView(index, 0);
                    }
                }
            } else {
                if (selected != undefined)
                    selected = [];
            }
        }
        
    };


    // -------------------------------------------------------------------------------------------------------------------
    this.findGridRecordIndex = function (array, key, value) {
        return FindIndex(array, key, value);
    };


    function FindIndex(array, key, value) {
        var length = array.length;
        for (var i = 0; i < length; i++) {
            if (array[i][key] === value) {
                return i;
            }
        }
        return null;
    };

    // ------------------------------------------------------------------------------------------------------------------
    // Context Menu Item Formatter
    this.cxtMenuItemFormatter = function (cxtMnu, row, data) {
        return CxtMenuItemFormatter(cxtMnu, row, data);
    };

    function CxtMenuItemFormatter(cxtMnu, row, data) {
        var items = [];
        var header = null;
        angular.forEach(cxtMnu, function (x) {
            if (x.isSeperator == true) {
                header = _enum.cxtMenuHeader.seperator;
                items.push({ header: header });
            } else {
                if (x.isAllow == true) {
                    header = StringFormat(_enum.cxtMenuHeader.enable_item, x.header);
                    items.push({ header: header, action: x.action, row: row, data: data });
                } else {
                    header = StringFormat(_enum.cxtMenuHeader.disable_item, x.header);
                    items.push({ header: header });
                }
            }
        });
        return items;
    };

    // ------------------------------------------------------------------------------------------------------------------
    // Hide Popup Form
    this.hidePopup = function (popup) {
        if (popup) {
            popup.hide();
        }
    }

    // ------------------------------------------------------------------------------------------------------------------
    // Show Popup Form
    this.showPopup = function (popup) {
        if (popup) {
            popup.show(true);
            popup.invalidate(false);                 // Refresh Edit form position at center.
        }
    }

    // ------------------------------------------------------------------------------------------------------------------
    // String Format
    this.stringFormat = function () {
        var s = arguments[0];
        for (var i = 0; i < arguments.length - 1; i++) {
            var reg = new RegExp("\\{" + i + "\\}", "gm");
            s = s.replace(reg, arguments[i + 1]);
        }
        return s;
    }
    function StringFormat() {
        var s = arguments[0];
        for (var i = 0; i < arguments.length - 1; i++) {
            var reg = new RegExp("\\{" + i + "\\}", "gm");
            s = s.replace(reg, arguments[i + 1]);
        }
        return s;
    }
   
    // ---------------------------------------------------------------------------------------------------------------------
    // 2.0.8.0 (2019-7-10)  Add No. of files
    this.uploadSizeProgressMessage = function (uploaded, totalsize, curfile, numfiles) {

        var msg = "", u1 = "", u2 = "", s1 = 0, s2 = 0;

        // Convert Uploaded
        if (uploaded <= _enum.byte.KB) {
            s1 = uploaded.toFixed(2);
            u1 = LoadResourceString("unit_byte");
        } else if (uploaded > _enum.byte.KB && uploaded <= _enum.byte.MB) {
            s1 = (uploaded / _enum.byte.KB).toFixed(2);
            u1 = LoadResourceString("unit_KB");
        } else if (uploaded > _enum.byte.MB) {
            s1 = (uploaded / _enum.byte.MB).toFixed(2);
            u1 = LoadResourceString("unit_MB");
        }
            
        // Convert Totalsize
        if (totalsize <= _enum.byte.KB) {
            s2 = totalsize.toFixed(2);
            u2 = LoadResourceString("unit_byte");
        } else if (totalsize > _enum.byte.KB && totalsize <= _enum.byte.MB) {
            s2 = (totalsize / _enum.byte.KB).toFixed(2);
            u2 = LoadResourceString("unit_KB");
        } else if (totalsize > _enum.byte.MB) {
            s2 = (totalsize / _enum.byte.MB).toFixed(2);
            u2 = LoadResourceString("unit_MB");
        }

        // 2.0.8.0 (2019-7-10)
        // Progress Message
        if (curfile && numfiles) {
            msg = StringFormat(LoadResourceString("status_UploadMultiFile_withCurrentUploadSize"), curfile, numfiles, s1, u1, s2, u2);
        } else {
            msg = StringFormat(LoadResourceString("status_UploadFile_withCurrentUploadSize"), s1, u1, s2, u2);
        }
      
        return msg;
    }
    
    // ----------------------------------------------------------------------------------------------------------------------
    this.loadResourceString = function (key) {
        return LoadResourceString(key);
    }
    function LoadResourceString(key) {
        var str = "";
        if (_widget_config.rsx != undefined) {
            str = unescape(_widget_config.rsx[key]);        // 2.2.2.0 (2022-1-25)  Improper Neutralization of Script-Related HTML Tags in a Web Page (Basic XSS) (CWE ID80)
        }
        return str;
    }

    // ----------------------------------------------------------------------------------------------------------------------
    this.isNullOrWhitespace = function (input) {
        if (typeof input !== 'string') return true;
        if (typeof input === 'undefined' || input == null) return true;
        return input.replace(/\s/g, '').length < 1;
    }

    // ----------------------------------------------------------------------------------------------------------------------
    this.clone = function (data) {
        return Clone(data);        // clone
    }
    // 2.1.5.0 (2021-9-8)
    function Clone(data){
        return ParseDateFormat(JSON.parse(JSON.stringify(data)));        // clone
    }


    // ----------------------------------------------------------------------------------------------------------------------
    // Detect IE/Edge
    this.detectIE = function () {
        return DetectIE();
    };

    function DetectIE() {
        var ua = window.navigator.userAgent;

        // Test values; Uncomment to check result …

        // IE 10
        // ua = 'Mozilla/5.0 (compatible; MSIE 10.0; Windows NT 6.2; Trident/6.0)';

        // IE 11
        // ua = 'Mozilla/5.0 (Windows NT 6.3; Trident/7.0; rv:11.0) like Gecko';

        // Edge 12 (Spartan)
        // ua = 'Mozilla/5.0 (Windows NT 10.0; WOW64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/39.0.2171.71 Safari/537.36 Edge/12.0';

        // Edge 13
        // ua = 'Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/46.0.2486.0 Safari/537.36 Edge/13.10586';

        // EDGE Chromuium
        // ua = Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/85.0.4183.102 Safari/537.36 Edg/85.0.564.51

        var msie = ua.indexOf('MSIE ');
        if (msie > 0) {
            // IE 10 or older => return version number
            return parseInt(ua.substring(msie + 5, ua.indexOf('.', msie)), 10);
        }

        var trident = ua.indexOf('Trident/');
        if (trident > 0) {
            // IE 11 => return version number
            var rv = ua.indexOf('rv:');
            return parseInt(ua.substring(rv + 3, ua.indexOf('.', rv)), 10);
        }

        var edge = ua.indexOf('Edge/');
        if (edge > 0) {
            // Edge (IE 12+) => return version number
            return parseInt(ua.substring(edge + 5, ua.indexOf('.', edge)), 10);
        }

        // 2.1.1.0  (2020-9-22)
        // EDGE Chromuium
        var edge = ua.indexOf('Edg/');
        if (edge > 0) {
            return parseInt(ua.substring(edge + 4, ua.indexOf('.', edge)), 10);
        }

        // other browser
        return false;
    }


    // ----------------------------------------------------------------------------------------------------------------------
    // 2.0.9.0 (2019-11-11)
    // Detect iOS
    this.detect_iOS = function () {
        var userAgent = window.navigator.userAgent.toLowerCase();
        return /iphone|ipod|ipad/.test(userAgent);
    };


    // ------------------------------------------------------------------------------------------------------------------------
    // 2.0.11.0 (2019-12-14)
    this.closeExpanders = function () {

        // ----------------------------------------------------------------------------------------------------
        // This code would cause this error
        // Error: $rootScope:inprog  Action Already In Progress

        //var elements = document.getElementsByClassName('glyphicon-chevron-up togglebtn roundbtn');
        //var len = elements.length;
        //if (len > 0) {
        //    for (var i = len - 1; i >= 0; i--) {        // Reverse iterate
        //        elements[i].click();
        //    }
        //}
        // -------------------------------------------------------------------------------------------------


        var elements = document.getElementsByClassName('popover');
        var len = elements.length;
        if (len > 0) {
            for (var i = len - 1; i >= 0; i--) {        // Reverse iterate
                if (elements[i]) {
                    var wj_ctrl = elements[i]['$WJ-CTRL'];
                    var wj_ownr = elements[i]['$WJ-OWNR'];
                    if (wj_ctrl) {
                        if (typeof wj_ctrl._visible != undefined && typeof wj_ctrl.hide != undefined) {
                            if (wj_ctrl._visible == true) {
                                // Hide Popup
                                wj_ctrl.hide();

                                // Resume Toogle Button (Owner) as Chevron Down
                                if (wj_ownr) {
                                    var id = '#' + wj_ownr.id;
                                    if ($(id).hasClass("glyphicon-chevron-up")) {
                                        $(id).removeClass("glyphicon-chevron-up");
                                        $(id).addClass("glyphicon-chevron-down");
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }

    };

    // ------------------------------------------------------------------------------------------------------------------------
    // 2.1.4.0 (2021-8-10)
    // for example;   filename = 'test133.pdf', ext_lst = ['pdf']
    this.validateFileName = function (filename, ext_lst) {
        var ret = false;

        // Check File Name (Windows)
        var rg1 = /^[^\\/:\*\?"<>\|]+$/;                        // forbidden characters \ / : * ? " < > |
        var rg2 = /^\./;                                        // cannot start with dot (.)
        var rg3 = /^(nul|prn|con|lpt[0-9]|com[0-9])(\.|$)/i;    // forbidden file names

        ret = rg1.test(filename) && !rg2.test(filename) && !rg3.test(filename);

        // Check Extension
        if (Array.isArray(ext_lst)) {
            if (ext_lst.length > 0) {
                var exts = '';
                ext_lst.forEach(function (x) {
                    exts = exts + '\\.' + x + '|';
                });
                exts = exts.substring(0, exts.length - 1);
                var ext_pat = '(' + exts + ')$';
                var rg0 = new RegExp(ext_pat, 'i');       // For example, /(\.jpg|\.jpeg|\.png|\.gif)$/i

                ret = rg0.exec(filename) && ret;
            }
        }

        return ret;
    };

    // ------------------------------------------------------------------------------------------------------------------------
    // 2.2.2.0 (2022-1-22)  Check URL this relative Path
    this.isRelativeURL = function (url) {
        var exp = new RegExp('^(?:[a-z]+:)?//', 'i');
        return !exp.test(url);
    };

    // ------------------------------------------------------------------------------------------------------------------------
    // 2.2.2.0 (2022-1-27)  
    /**
     * Sanitize a URL.
     *
     * Source @braintree/sanitize-url
     * <https://github.com/braintree/sanitize-url>
     *
     * @param {string} url
     * @return {string}
    */
    this.sanitizedURL = function (url) {
        return sanitizeUrl(url);
    };


    function sanitizeUrl(url) {
        if (!url) {
            return "about:blank";
        }

        var invalidProtocolRegex = /^(%20|\s)*(javascript|data|vbscript)/im;
        var ctrlCharactersRegex = /[^\x20-\x7EÀ-ž]/gim;
        var urlSchemeRegex = /^([^:]+):/gm;
        var relativeFirstCharacters = [".", "/"];

        function _isRelativeUrlWithoutProtocol(url) {
            return relativeFirstCharacters.indexOf(url[0]) > -1;
        }

        var sanitizedUrl = url.replace(ctrlCharactersRegex, "").trim();
        if (_isRelativeUrlWithoutProtocol(sanitizedUrl)) {
            return sanitizedUrl;
        }

        var urlSchemeParseResults = sanitizedUrl.match(urlSchemeRegex);
        if (!urlSchemeParseResults) {
            return sanitizedUrl;
        }

        var urlScheme = urlSchemeParseResults[0];
        if (invalidProtocolRegex.test(urlScheme)) {
            return "about:blank";
        }

        return sanitizedUrl;
    }



    // ------------------------------------------------------------------------------------------------------------------------
    // 1.9.7.0 (2018-7-20)  Comparing 2 arrays (this is to debug angulars.equals)
    this.compareObjects = function (o, p) {
        return CompareObjects(o, p);
    };

    function CompareObjects(o, p) {
        var i,
            keysO = Object.keys(o).sort(),
            keysP = Object.keys(p).sort();
        if (keysO.length !== keysP.length)
            return false;//not the same nr of keys
        if (keysO.join('') !== keysP.join(''))
            return false;//different keys
        for (i = 0; i < keysO.length; ++i) {
            if (o[keysO[i]] instanceof Array) {
                if (!(p[keysO[i]] instanceof Array))
                    return false;
                //if (compareObjects(o[keysO[i]], p[keysO[i]] === false) return false
                //would work, too, and perhaps is a better fit, still, this is easy, too
                if (p[keysO[i]].sort().join('') !== o[keysO[i]].sort().join(''))
                    return false;
            }
            else if (o[keysO[i]] instanceof Date) {
                if (!(p[keysO[i]] instanceof Date))
                    return false;
                if (('' + o[keysO[i]]) !== ('' + p[keysO[i]]))
                    return false;
            }
            else if (o[keysO[i]] instanceof Function) {
                if (!(p[keysO[i]] instanceof Function))
                    return false;
                //ignore functions, or check them regardless?
            }
            else if (o[keysO[i]] instanceof Object) {
                if (!(p[keysO[i]] instanceof Object))
                    return false;
                if (o[keysO[i]] === o) {//self reference?
                    if (p[keysO[i]] !== p)
                        return false;
                }
                else if (compareObjects(o[keysO[i]], p[keysO[i]]) === false)
                    return false;//WARNING: does not deal with circular refs other than ^^
            }
            if (o[keysO[i]] !== p[keysO[i]]) {  //change !== to != for loose comparison
                console.log(keysO[i]);
                console.log("o: " + o[keysO[i]]);
                console.log("p: " + p[keysO[i]]);
                return false;//not the same value
            }

        }
        return true;
    }


}]);