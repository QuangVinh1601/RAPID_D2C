// Nav Menu Controller
//'use strict';


var app = angular.module('app', ['wj', 'angucomplete-alt', 'ngSanitize', 'ngFileUpload', 'ngAnimate', 'ui.bootstrap', 'ui.mask', 'ng-currency', 'resize']);

// Intercept HTTP Request and Reponse and Disable IE ajax request caching
// 1. 
app.config(['$httpProvider', '$compileProvider',  function ($httpProvider, $compileProvider) {


    // ----------------------------------------------------------------------------------------------
    // 1.9.7.0 (2018-7-20)    Disable IE ajax request caching issue
    if (!$httpProvider.defaults.headers.get) {
        $httpProvider.defaults.headers.get = {};
    }

    $httpProvider.defaults.headers.get['If-Modified-Since'] = 'Mon, 26 Jul 1997 05:00:00 GMT';
    $httpProvider.defaults.headers.get['Cache-Control'] = 'no-cache';
    //$httpProvider.defaults.headers.get['Pragma'] = 'no-cache';    // 2024-10-22 Pragma (Deprecated Header)


    // ------------------------------------------------------------------------------------------------
    // Intercept HTTP Request and Reponse

    //$compileProvider.debugInfoEnabled(false);
    $httpProvider.interceptors.push('_httpInterceptor');
   
}]);

// UI Mask
// 2.
app.config(['uiMask.ConfigProvider', function (uiMaskConfigProvider) {
    //uiMaskConfigProvider.maskDefinitions({ 'A': /[a-z]/, '*': /[a-zA-Z0-9]/ });
    uiMaskConfigProvider.clearOnBlur(false);
    //uiMaskConfigProvider.eventsToHandle(['input', 'keyup', 'click']);
    uiMaskConfigProvider.allowInvalidValue(true);
}]);


// _widget_config: JSON Data for srch, srch, tab, dgc .....
app.controller('navCtrl', [ '$timeout', '$interval', '$rootScope', '$scope', '$http', '_service', '_widget_config', '_reminder', '_enum', '_httpInterceptor',
    function (  $timeout, $interval, $rootScope, $scope, $http, _service, _widget_config, _reminder, _enum, _httpInterceptor) {

     


        // Reference: https://github.com/angular/angular.js/wiki/Understanding-Scopes#ng-include
        // Please implement controller variables as object array (not a primitive (e.g., number, string, boolean))
        // otherwise,  these values cannot be inherited by 
        // ng-repeat, ng-switch, ng-view, ng-include  (these directive will create child scope)

        // ---------------------------------------------------------------------------------------------------------------------
        // Let child scope ('appCtrl') put his $scope here.
        $scope.child = {};

        $scope.url = {
            appPath: "/",
            controller: ""
        };
        //$scope.cvPaging = [];     // Define it firstly.
        //$scope.paging = {};
        $scope.qryparam = "";

        $scope.mainFormId = "MainDataGrid";

        $scope.enc_fields = [];             // 2.1.5.0 (2021-8-30)

        // Load Init Widget Config from Razor 
        if (_widget_config) {

            // Main Form Id (default MainDataGrid)
            if (_widget_config.formId)
                $scope.mainFormId = _widget_config.formId;

            // If Main Form has Container Tabs (SFU, UseSetup)
            if (_widget_config.tabMaster)
                $scope.tabItemsMaster = _widget_config.tabMaster;


            // AppPath and Controller Name
            if (_widget_config.appPath)
                $scope.url.appPath = _widget_config.appPath;
            if (_widget_config.controller)
                $scope.url.controller = _widget_config.controller;          // Controller not ready use.

            // Browser Title
            if (_widget_config.title)
                $scope.title = _widget_config.title;

            // SignalR Hub Logging
            if (_widget_config.hub_logging)
                $scope.hub_logging = _widget_config.hub_logging;

            // Role Based
            if (_widget_config.role_based)
                $scope.role_based = _widget_config.role_based;
            
            // alt provider
            if (_widget_config.alt_provider)
                $scope.alt_provider = _widget_config.alt_provider;

            // 1.9.2.0 (2018-4-23)
            // client
            if (_widget_config.client)
                $scope.client = _widget_config.client;

            // Date and System Config
            if (_widget_config.today)
                $scope.today = _service.parseDateFormat(_widget_config.today);
            if (_widget_config.shortdate_fmt)
                $scope.shortdate_fmt = _widget_config.shortdate_fmt;
            if (_widget_config.syscfg) {
                $scope.syscfg = _widget_config.syscfg;
            }

            // NavBar Configuration
            if (_widget_config.menu)
                $scope.menuItems = _widget_config.menu;
            if (_widget_config.search_oper)
                $scope.searchOperators = _widget_config.search_oper;

            // 2.1.4.0 (2021-7-25)
            // Secret
            if (_widget_config.secret) {
                $scope.secret = _widget_config.secret;
            }

            // 2.1.5.0 (2021-8-30)
            if (_widget_config.enc_fields) {
                $scope.enc_fields = _widget_config.enc_fields;
            }

            // 2.2.3.0 (2022-12-7)
            if (_widget_config.timezone) {
                $scope.timezone = _widget_config.timezone;
            }

        }


        // Show Search Bar
        $scope.showSearchBar = true;
        $scope.setShowSearchBar = function (show) {
            $scope.showSearchBar = show;
        };

        // Show Footer Bar
        $scope.showFooterBar = true;
        $scope.setShowFooterBar = function (show) {
            $scope.showFooterBar = show;
            //$scope.showFooterBar = false;
        };


        // Get Current Child (Main DataGrid)
        $scope.currentChild = function () {
            return $scope.child;
        };
        $scope.currentPaging = function () {
            return $scope.paging;
        };
        $scope.currentQryParam = function () {
            return $scope.qryparam;
        };

        $scope.forms = [];          // formId; scope;
        $scope.currFormId = null;   

        // Search Form Scope by Id
        $scope.findFormbyId = function (formId) {
            var form = null;
            var forms = $scope.forms.filter(function (x) { return x.formId == formId; });
            if (forms.length > 0) {
                form = forms[0].scope;
            }
            return form;
        };


        // Set Current Form
        $scope.$on("mainform:currentform", function (s, e) {
            $scope.currFormId = e;
            var curForm = $scope.findFormbyId(e);
            if (curForm) {
                $scope.child = curForm;

                // Switch SearchFields, paging, Quy
                $scope.searchFields = curForm.searchFields ? curForm.searchFields : [];
               // $scope.paging = curForm.paging ? curForm.paging : {};
                $scope.qryparam = curForm.qryparam ? curForm.qryparam : "";
            }
        });

        // After MainGrid Ready, plug related config here.
        $scope.$on("mainform:loaded", function (s, e) {

            var formId = e.formId;
            var scope = e.scope;
            if ($scope.mainFormId === formId) {

                $scope.child = scope;     // Get $scope from child Controller;
                
                // Save Form information
                $scope.currFormId = formId;
                $scope.forms.push({formId: formId, scope: scope});     

                // Main datagrid Configuration
                $scope.loadConfig(scope, _widget_config);

                // Loading Search Fields
                $scope.searchFields = _widget_config.search;

                // Load Data 
                if (scope.mvcController) {
                    var option = { formId: formId };
                    if(e["load_spinner"] != undefined){
                        option["load_spinner"] = e.load_spinner;
                    }
                    $scope.initData($scope.url.appPath, scope.mvcController, option);
                }

            } else {
                // Save Form information
                $scope.forms.push({ formId: formId, scope: scope });

                // Other Main Datagrid
                var cfgName = e.cfgName
                $scope.loadConfig(scope, _widget_config[cfgName]);

                // Load Data 
                if (scope.mvcController) {
                    var option = { formId: formId };
                    if (e["load_spinner"] != undefined) {
                        option["load_spinner"] = e.load_spinner;
                    }
                    $scope.initData($scope.url.appPath, scope.mvcController, option);
                }
            }

        });

        $scope.loadConfig = function (scope, config) {
            if (config) {

                scope.searchFields = config.search ? config.search : null;
                scope.tabItems = config.tab ? config.tab : null;
                //scope.tabItemsMaster = config.tabMaster ? config.tabMaster : null;
                scope.dgColumns = config.dgc ? config.dgc : null;
                scope.perm = config.perm ? config.perm : null;
                scope.sr = config.sr ? config.sr : null;
                scope.cxtMnu = config.cxtMnu ? config.cxtMnu : null;
                scope.running_task = config.running_task ? config.running_task : null;
                scope.export = config.export ? config.export : null;
                scope.newRec = config.newRec ? config.newRec : null;        

                var name = null;

                // other permission if exists
                var lst_perm = Object.keys(config).filter(function (x) {
                    return x.indexOf('perm') > -1 && (x != "perm");
                });
                var len_p = lst_perm.length;
                for (l = 0; l < len_p; ++l) {
                    name = lst_perm[l];
                    scope[name] = config[name];
                }

                // datagrid Columns if exists
                var lst_dgc = Object.keys(config).filter(function (x) {
                    return x.indexOf('dgc') > -1 && (x != "dgc");
                });
                var len_d = lst_dgc.length;
                for (k = 0; k < len_d; ++k) {
                    name = lst_dgc[k];
                    scope[name] = config[name];
                }

                // LOV lists if exists
                var lst_lov = Object.keys(config).filter(function (x) {
                    return x.indexOf('lov_') > -1;
                });
                var len_l = lst_lov.length;
                for (j = 0; j < len_l; ++j) {
                    name = lst_lov[j];
                    scope[name] = config[name];
                }

                // Sub Items Configuration if exists
                if (config.children) {
                    var lst_partial = Object.keys(config.children).filter(function (x) {
                        return x.indexOf('partial_') > -1;
                    });
                    var len_p = lst_partial.length;
                    for (i = 0; i < len_p; ++i) {
                        name = lst_partial[i];
                        scope[name] = config.children[name];
                    }
                }

            }
        }

        // Loading Init Reminder
        $scope.isReminder = false;
        $scope.initMsg = null;
        $scope.reminderTimerPeriod = 1500;
        if (_reminder) {
            if (!angular.equals(_reminder, {})) {
                $scope.isReminder = true;
                $scope.initMsg = _reminder;
            }
        }

        // Date for Transaction Effective Date popup box
        // Init Today from Server
        $scope.transEffDtDlg = {
            event: "",
            date: $scope.today
        };

        // Get Token
        var el = document.querySelector("input[name=__RequestVerificationToken]");
        if (el) {
            var headers = {};
            headers["__RequestVerificationToken"] = el.value;
            $scope.tokenHeader = headers;
        }

     
        // ------------------------------------------------------------------
        // Timer 1 is used for checking whenever show up sticker footer
        //// Timer 1 (200ms) for call $scope.apply()
        //$interval(function () {
        //    // Actually do nothing but want to call $scope.$apply()
        //}, 200);
        // ------------------------------------------------------------------
        $scope.timeSignalR = new Date();
        $scope.updateTimeSignalR = function () {
            $scope.timeSignalR = new Date();
       //     $scope.isRunningTask = true;

        };


        // Timer 2 (20s)  Check whenever the client is idle over Form Authention timeout
         $interval(function () {
            if (_widget_config.timeout != undefined) {

                var curTime = new Date();

                var prvTime = _httpInterceptor.getLastRqtTime();        // Last time for HttpRequest

                if ($scope.timeSignalR > prvTime) {                     // Last time for connecting SignalR Hub
                    prvTime = $scope.timeSignalR;
                } else {
          //          $scope.isRunningTask = false;
                }

                var diff = curTime - prvTime;
                var minutes = Math.round(diff / 60000);
                if (minutes >= _widget_config.timeout) {
                    Logoff();
                } else {
                    KeepSessionAlive();          // Polling to server in order to keep session alive.
                }
            }
        }, 20000);

         // 2.0.1.0 (2018-8-15)
         $scope.isRunningTask = false;               
         $scope.update_isRunningTask = function (b) {
             $scope.isRunningTask = b;
         };


         // Keep Session Alive : Post HTTP request to do so (simple) and request to renew Form Auth Ticket when running long time task.
         function KeepSessionAlive() {
             var url = $scope.url.appPath + "Account/CheckAuthTicket";
             var data = {
                 c: $scope.isRunningTask
             };
             $http({
                 method: 'POST',
                 url: url,
                 headers: $scope.tokenHeader,
                 data: data
             }).then(function successCallback(response) {
                 // As Session or Form Auth ticket timeout, the request will be redirected to ~/Account/Login
                 if (typeof response.data.result !== "undefined") {
                     if (response.data.result == false)
                         window.location = $scope.url.appPath;
                 } else {
                     window.location = $scope.url.appPath;  // If response data do not define "result" field, request is already redirected due to session timeout.
                 }
             }, function errorCallback(response) {

             });

         };


        // Lock out widgets during Edit Mode
        // 
        $scope.lockScreen = false;          // Global lockScreen Variable
        //$scope.mainGrid = null;

        // Search 
        $scope.search = {
            selParam: {},
            type: "text",
            val_txt: null,
            val_bool: true,
            val_dat: $scope.today
        };

        $scope.autoList = {};
     
        function PromptMessageBox(response) {
            // console.log(response);
           // alert(response.statusText);

            // 2.1.5.0 (2021-8-25)
            var content = (response.status == 400) ? "msg_msg_InvalidRequest" : response.statusText;
            ShowMessageBox({
                clickAction1: null,
                clickOption1: null,
                focusButton: "1",                           // WC 2018-11-15
                convert: true,
                icon: 'warning',
                title: 'msg_title_RapidSearch',             
                content: content,                
                button1: 'btn_OK',
                style_btn1: ''
            });
        };

        // 2.0.9.0 (2019-11-11)
        $scope.iOS = _service.detect_iOS();
    
        //console.log($scope.iOS);

        // common function
        function FillMainGrid(response, option) {

            // Search calling Form
            var curForm = null;
            if (option) {
                if (option.formId) {
                    curForm = $scope.findFormbyId(option.formId);
                }
            }

            var form = curForm ? curForm : $scope.currentChild();
            var paging = curForm ? curForm.paging : $scope.currentPaging();
            //var qryparam = curForm ? curForm.qryparam : $scope.currentQryParam();

            _service.decryptFields(response.data.data);                 // 2.1.5.0 (2021-8-30)
            var data = _service.parseDateFormat(response.data.data);
            var cvPaging  = form.setPagingData(data);
            
         
            

            // ---------------------------------------------------------------------------------------
            if (response.data.paging) {     // 1.9.5.0
                paging.totalCount = response.data.paging.count;
                paging.currPage = response.data.paging.curr_page;
                paging.totalPage = response.data.paging.total_page;
                paging.itemStart = response.data.paging.item_start;
                paging.itemEnd = response.data.paging.item_end;
            }
           

            form.qryparam = response.data.qry;          // Store qryparam value 

            $scope.qryparam = response.data.qry;        // Update Footer


            // 2.0.1.0 (2018-8-29)   Load LOV then data
            // Get all lov_* objects and put them into $scope.lov_* which is listbox array
            // e.g. $scope.lov_race = response.data.lov_race;
            var lst_lov = Object.keys(response.data).filter(function (x) {
                return x.indexOf('lov_') > -1;
            });
            var length = lst_lov.length;
            for (i = 0; i < length; ++i) {
                var name = lst_lov[i];
                form[name] = response.data[name];
            }


            // Select the first record if option is undefined. 
            // Otherwise, search selected record based on id and field name.
            // _service.selectGridRecordByIdx(child.mainGrid, cvPaging, option, child.Selected);


            if (data.length > 0) {
              
                var index = 0
                if (option) {
                    if (option.refresh) {
                        if ((option.refresh["field"] != undefined) && (option.refresh["id"] != undefined)) {
                            var new_index = FindIndex(data, option.refresh.field, option.refresh.id);
                            if (new_index != null)
                                index = new_index;
                        }
                    }
                }
                form.watchSelected = false;                 // 2.0.1.0 (2018-8-14)      Turn off $scope.onValueChanged before update form.Selected
                form.Selected = data[index];
                form.getDetailsData(form.Selected);         // For Details Data if need.
                if (index > -1) {
                   
                    if (form.mainGrid) {
                        if (!$scope.iOS) {
                            setTimeout(function () {                    // 2.0.9.0 (2019-11-6)
                                form.mainGrid.focus();
                                form.mainGrid.scrollIntoView(index, -1, true);
                            }, 250);
                        }
                        else {
                            form.mainGrid.focus();
                            form.mainGrid.scrollIntoView(index, -1, true);
                        }
                    }

                    // 1.9.4.0 (2018-5-30) Bug fix
                    if (cvPaging) {
                        if (typeof cvPaging.moveCurrentToPosition !== "undefined")        // 1.9.3.0 (2018-5-30)
                            cvPaging.moveCurrentToPosition(index);
                        if (typeof cvPaging.refresh !== "undefined") {  // 1.9.3.0 (2018-5-30)
                            cvPaging.refresh();
                        }                      
                            
                    }
                }

                
            }
            else {
                // Clear up Detail Format?
                form.Selected = {};
                if (typeof form.getData_Clean !== "undefined")        // 2.0.1.0 (2018-9-5)
                    form.getData_Clean();         
            }

           
            // Go to Details Tab
            $scope.gotoDetailsTab(form);


            // MainGrid Resume initial stage
            $rootScope.$broadcast('mainform:initstage', form.formId);


            // Refresh Title which may be overwriten by "Waiting for response from xxxx" from Edge 
            // 2.0.3.0 (2018-11-23)
            document.title = $scope.title;

        };

        function CleanData(option) {

            // Search calling Form
            var curForm = null;
            if (option) {
                if (option.formId) {
                    curForm = $scope.findFormbyId(option.formId);
                }
            }

            var form = curForm ? curForm : $scope.currentChild();
            var paging = curForm ? curForm.paging : $scope.currentPaging();
            var qryparam = curForm ? curForm.qryparam : $scope.currentQryParam();

            paging = {};
            qryparam = null;
            form.setPagingData([]);
            form.Selected = null;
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

        // option is passed from e from "mainform:refreshdata"
        //
        // there is e.refresh, e.show_all_users....
        function MoveToPage(appPath, controller, page_num, option, formId) {

            // ----------------------------------------------------------
            // URL
            var url = appPath + controller + "/page";

            // ----------------------------------------------------------
            // Params
            var params = { id: page_num };

            var bLoadSpinner = true;
            var bShowFooter = false;

            if (option) {

                if(option.cleanData){
                    CleanData(option);
                }

                // If page_num is set
                if (option["page_num"] != undefined) {
                    params["id"] = option.page_num;
                }

                // Show/Hide Spinner Screen 
                if(option["load_spinner"] != undefined){
                    bLoadSpinner = option.load_spinner;
                }

                // Show Sticker Footer
                if (option["show_footer"] != undefined) {
                    bShowFooter = option.show_footer;
                }

            }

            
            // Start Spinner
            if (bLoadSpinner)
                $scope.startSpinner();

            // Set Extra Parameters
            var form = formId ? $scope.findFormbyId(formId) : null;
            if (form) {
                form.moveToPageExtraParams(params);
            }


            $http({
                url: url,
                method: "POST",
                headers: $scope.tokenHeader,
                data: params
            })
              .then(function (response) {
                  FillMainGrid(response, option);
              })
              .finally(function (response) {
                  // Stop Spinner
                  if (bLoadSpinner)
                      $scope.stopSpinner();
                  if (bShowFooter)
                      $scope.showFooter(1500);

                  $scope.promptInitMsg();
              });
        };

        function ResetSearchBar() {
            $scope.$broadcast('angucomplete-alt:clearInput', 'autoSearch1');

            $scope.search = {
                selParam: {},
                type: "text",
                val_txt: null,
                val_bool: true,
                val_dat: $scope.today
            };

        };

        // 2.1.3.0 (2021-7-1)   Add controller
        // 2.1.4.0 (2021-7-25)  CheckPermission
        // 2.2.4.0 (2023-1-31)  Change to $scope.currentChild().mvcController
        function LoadAutoComplete(field, filter, timeoutPromise) {
            //var controller = null;
            //if (typeof $scope.url !== 'undefined') {
            //    if (typeof $scope.url.controller !== 'undefined') {
            //        controller = $scope.url.controller;
            //    }
            //}
            var controller =$scope.currentChild().mvcController;  // $scope.url.controller
            

            var url = $scope.url.appPath + "Home/LoadAutoComplete";
            var param = {
                field: field,
                filter: filter,
                ctrl: controller
            };
            var jst = JSON.stringify(param);
            var p = CryptoJS.AES.encrypt(jst, $scope.secret).toString();
            var data = { p: p };
            var config = {
                url: url,
                method: 'POST',
                data: data,
                timeout: timeoutPromise,
                headers: $scope.tokenHeader
            };

            return $http(config);
        }

        // TESTING
        function LoadAutoCompleteField(x) {
            //  var params = {
            //      field: x.field
            //  };

            //  var url = window.location.origin + $scope.url.appPath + "Home/LoadAutoComplete";
            //  $http({
            //      url: url,
            //      method: "GET",
            //      headers: $scope.tokenHeader,
            //      params: params
            //  })
            //    .then(function (response) {
            //        $scope.autoList = response.data;
            //    })
            //.finally(function (response) {
            //});

        };

        // ---------------------------------------------------------------------------------------------------------------------
        // Menu
        // 2.0.3.0 (2018-11-16)     Trick to reload page if current page is the one selected from menu
        $scope.onClickMenu = function (action) {
            if (action == 'logout') {
                ShowMessageBox({
                    clickAction1: 'logout',
                    clickOption1: null,
                    focusButton: "1",                           // WC 2018-11-15
                    convert: true,
                    icon: 'warning',
                    title: 'msg_title_Exit_System',             // String Resource name
                    content: 'msg_msg_Confirm_Logout',          //'msg_msg_DownloadBillFiles_Info|BILL_OUT_CCCON_010714110552.txt|1234',
                    button1: 'btn_Yes',
                    button2: 'btn_No',
                    style_btn1: '',
                    style_btn2: ''
                });
            } else {
                //console.log(action);
                //console.log(window.location.pathname);

                // 2.0.3.0 (2018-11-16)
                if (window.location.pathname == action) {
                    window.location.reload();
                }
            }
        }

        function Logoff() {
            var url = $scope.url.appPath + "Account/LogOff";
            $http({
                method: 'POST',
                url: url
            }).then(function successCallback(response) {
                if (response.data.result) {
                    // 2.2.4.0 (2023-2-1)
                    if ($scope.alt_provider) {
                        window.location = $scope.url.appPath + '?provider=alt';
                    } else {
                        window.location = $scope.url.appPath;
                    }
                }
            }, function errorCallback(response) {

            });
        };

        // ---------------------------------------------------------------------------------------------------------------------
        // Message Box
        $scope.$on("messageBox:show", function (s, e) {
            ShowMessageBox(e);
        });

        function ShowMessageBox(d) {
            // Update dlgModel variables
            $scope.dlgModel.clickAction1 = d.clickAction1;
            $scope.dlgModel.clickOption1 = d.clickOption1;
            $scope.dlgModel.clickAction2 = d.clickAction2;
            $scope.dlgModel.clickOption2 = d.clickOption2;
            $scope.dlgModel.style_btn1 = d.style_btn1;
            $scope.dlgModel.style_btn2 = d.style_btn2;

            // 2.0.2.0 (2018-11-15)  Add Focus Button
            if (d.focusButton) {
                $scope.dlgModel.focusButton = d.focusButton;
            }
            
            // 2.1.2.0 (2021-3-25)
            if (typeof d.htmlcodeconvert !== "undefined")
               $scope.dlgModel.htmlcodeconvert = d.htmlcodeconvert;


            $scope.dlgModel.icon = 'warning';
            if (d.icon) {
                $scope.dlgModel.icon = d.icon;
            }

            // If need convertStringValue from Resource File (RESX)
            if (d.convert) {

                $http({
                    url: "Home/ConvertString",
                    method: "POST",
                    headers: $scope.tokenHeader,
                    data: { d: d }
                })
                 .then(function (response) {
                     var data = response.data;
                     if (data) {

                        // Update dlgModel variables after ConvertResourceString
                        $scope.dlgModel.title = data.Title;
                        $scope.dlgModel.content = data.Content;
                        $scope.dlgModel.button1 = data.Button1;
                        $scope.dlgModel.button2 = data.Button2;
                     }
                     
                     $scope.dialogs.confirm.show(true);
                     $scope.dialogs.confirm.invalidate(false);      // 2.0.11.0 (2019-12-9)
                    
                 })
                 .finally(function (response) {
                 });



                //_service.ajax('GET', $scope.url.appPath, "home", "convertstring", $scope.tokenHeader, d).then(function (data) {
                //    if (data) {

                //        // Update dlgModel variables after ConvertResourceString
                //        $scope.dlgModel.title = data.Title;
                //        $scope.dlgModel.content = data.Content;
                //        $scope.dlgModel.button1 = data.Button1;
                //        $scope.dlgModel.button2 = data.Button2;
                //    }
                //    $scope.dialogs.confirm.show(true);
                //});
            } else {
                $scope.dlgModel.title = d.title;
                $scope.dlgModel.content = d.content;
                $scope.dlgModel.button1 = d.button1;
                $scope.dlgModel.button2 = d.button2;
                $scope.dialogs.confirm.show(true);
                $scope.dialogs.confirm.invalidate(false);      // 2.0.11.0 (2019-12-9)
            }

        }

        // 2.0.2.0 (2018-11-15)  Add Focus Button
        // Dummy Default  that popup will not shift position
        $scope.dlgModel = {
            clickAction1: "",
            clickOption1: null,
            clickAction2: "",
            clickOption2: null,
            focusButton: "1",               // 2.0.2.0 (2018-11-15)  Add Focus Button
            htmlcodeconvert: true,          // 2.1.2.0 (2021-3-25)
            icon: 'warning',
            title: 'dummy',
            content: 'dummy',
            button1: _service.loadResourceString('btn_Yes'),
            button2: _service.loadResourceString('btn_No'),
            style_btn1: '',
            style_btn2: ''
        };

        $scope.handleButton1 = function () {

            $scope.dialogs.confirm.hide();

            if ($scope.dlgModel.clickAction1 == 'logout') {
                Logoff();
            } else {
                // Broadcast Event to the child scope
                if ($scope.dlgModel.clickAction1)
                    $rootScope.$broadcast($scope.dlgModel.clickAction1, $scope.dlgModel.clickOption1);
            }
            $scope.dlgModel.clickAction1 = "";
            $scope.dlgModel.clickOption1 = null;

        };

        $scope.handleButton2 = function () {

            $scope.dialogs.confirm.hide();

            // Broadcast Event to the child scope
            if ($scope.dlgModel.clickAction2)
                $rootScope.$broadcast($scope.dlgModel.clickAction2, $scope.dlgModel.clickOption2);
            $scope.dlgModel.clickAction2 = "";
            $scope.dlgModel.clickOption2 = null;

        };

        $scope.onHidden = function (s, e) {

        };

        // 2.0.2.0 (2018-11-15)  Set focus on default button
        // 2.2.2.0 (2022-1-25)   Improper Neutralization of Script-Related HTML Tags in a Web Page (Basic XSS) (CWE ID 80)
        $scope.onShownConfirmDlg = function (s, e) {
            // Workaround to set focus after some time
            $timeout(function () {
                var button = encodeURI('#confirm_dlg_button' + $scope.dlgModel.focusButton);    // 2.2.2.0 (2022-1-25)
                $(button).focus();
            }, 250);

        };
        

        // ---------------------------------------------------------------------------------------------------------------------
        // Go to Details Tab of Current MainDataGrid
        $scope.gotoDetailsTab = function (form) {
            form.selTabId = 'tab_details';
            var selector = "#" + form.navTabId + " li:eq(0) a";
            $(selector).tab("show");
        };

        // ---------------------------------------------------------------------------------------------------------------------
        // Init Message
        $scope.promptInitMsg = function (period) {
            if (period) {
                $scope.reminderTimerPeriod = period;
            }

            $timeout(function () {
                if ($scope.isReminder) {
                    $scope.isReminder = false;
                    _service.promptMessageBox($scope.initMsg);
                }
            }, $scope.reminderTimerPeriod);
        };

        // ---------------------------------------------------------------------------------------------------------------------
        // Init Data
        $scope.initData = function (appPath, controller, option) {
            ResetSearchBar();
            var load = true;
            if (option) {
                if (option.formId) {
                    if (option.formId === "task_event") {
                        load = false;
                    }
                }
            }
            if (load) {
                MoveToPage(appPath, controller, 1, option, option.formId);
            }
        }

        // ---------------------------------------------------------------------------------------------------------------------
        // Page
        $scope.moveToPage = function (page_num, formId) {
            var form = formId ? $scope.findFormbyId(formId) : null;
            var controller = form ? form.mvcController : $scope.currentChild().mvcController;  // $scope.url.controller
            var option = formId ? { formId: formId } : null;
            MoveToPage($scope.url.appPath, controller, page_num, option, formId);
        }

        // Refresh Current Page
        $scope.$on("mainform:refreshdata", function (s, e) {

            //// Start Spinner
            //$scope.startSpinner();


            // Search calling Form
            var form = null;
            var formId = null;
            if (e) {
                if (e.formId) {
                    formId = e.formId
                    form =  $scope.findFormbyId(e.formId);
                }
            }

            var paging = form ? form.paging  : $scope.currentPaging();
            var controller = form ? form.mvcController : $scope.currentChild().mvcController;  // $scope.url.controller
            var option = e;

            var currPage = 1;
            if (paging) {
                if (paging.currPage) {
                    currPage = paging.currPage;
                }
            }
            if (currPage == 0) currPage = 1;

            MoveToPage($scope.url.appPath, controller, currPage, option, formId);
        });

        // ---------------------------------------------------------------------------------------------------------------------
        // Search Bar
        $scope.getSearchBarClass = function () {
            var ret = "pointer-enabled";
            var len = $scope.searchFields ? $scope.searchFields.length : 0;
            if ($scope.lockScreen || (len === 0)) {
                ret = "pointer-disabled";
            }
            return ret;
        };

        // ---------------------------------------------------------------------------------------------------------------------
        // Reset and Simple Search
        $scope.onDoReset = function () {

            // Start Spinner
            $scope.startSpinner();

            var option = $scope.currFormId ? { formId: $scope.currFormId } : null;
            var controller = $scope.currentChild().mvcController;  // $scope.url.controller
            var url = $scope.url.appPath + controller + "/AllRecords_Data";

            // Parameters
            var params = {page_num: 1};

            // Set Extra Parameters
            var form = $scope.findFormbyId($scope.currFormId);
            if (form) {
                form.resetExtraParams(params);
            }

            // Data
            $http({
                url: url,
                method: "POST",
                headers: $scope.tokenHeader,
                data: params,
            })
              .then(function (response) {
                  FillMainGrid(response, option);
              }, function (response) {
                 // PromptMessageBox(response);
              })
              .finally(function (response) {
                  // Stop Spinner
                  $scope.stopSpinner();
                  $scope.showFooter(1500);
              });


            ResetSearchBar();
        };

        $scope.onPressKeyDoSearch = function (event) {
            var code = event.keyCode;
            if (code == 13) {           // Only Capture ENTER
                $scope.onDoSearch();
            }
        };

        // 2.1.5.0 (2021-8-25)
        $scope.onDoSearch = function () {

            if ($scope.search.selParam) {
                if ($scope.search.selParam.field && $scope.search.selParam.name) {
                    var page_num = 1;
                    var type = $scope.search.selParam.type;
                    var display_par;


                    var value;
                    if (type == 'DateTime') {
                        value = _service.formatDate($scope.search.val_dat, true);
                        display_par = _service.formatDate($scope.search.val_dat);
                    }
                    else if (type == 'Boolean') {
                        value = $scope.search.val_bool;
                        display_par = value;
                    }
                    else {

                        // Workaround: it cannot bind $scope variable to autocomplete input value
                        var el = document.querySelector("input[name=autoSearch1]");
                        if (el) {
                            // alert(el.value);
                            $scope.search.val_txt = el.value;
                        }

                        value = $scope.search.val_txt;
                        display_par = value;
                    }


                    var params = {
                        field: $scope.search.selParam.field,
                        parameter: value,
                        display_field: $scope.search.selParam.name,
                        display_parameter: display_par,
                        type: type,
                        page_num: page_num
                    };

                    // Data
                    $scope.doSimpleSearch(params);
                }

            }


        };

        $scope.doSimpleSearch = function (par) {


            // Start Spinner
            $scope.startSpinner();

            var controller = $scope.currentChild().mvcController;  // $scope.url.controller
            var url = $scope.url.appPath + controller + "/SimpleSearch_Data";
            var option = $scope.currFormId ? { formId: $scope.currFormId } : null;

            // Paramter
            var params = { par: par };
            //if ($rootScope.showAllUsers && ($scope.currFormId === 'sfu_staging')) {     // Extra Paramter for SFU
            //    params['show_all_users'] = $rootScope.showAllUsers;
            //}
            // Set Extra Parameters
            var form = $scope.findFormbyId($scope.currFormId);
            if (form) {
                form.simpleSearchExtraParams(params);
            }

            // -------------------------------------------------------------------------------
            // Change POST data
           
            $http({
                url: url,
                method: "POST",
                data: params,
                headers: $scope.tokenHeader
            })
              .then(function (response) {
                  FillMainGrid(response, option);
              }, function (response) {
                  PromptMessageBox(response);
              })
              .finally(function (response) {
                  // Stop Spinner
                  $scope.stopSpinner();
                  $scope.showFooter(1500);
              });
        };

        $scope.onChangedField_SimpleSearch = function (x) {

            // Clean up AutoList firstly
            $scope.autoList = {};

            // Workaround for 
            $scope.$broadcast('angucomplete-alt:clearInput', 'autoSearch1');

            // Load search widget based on Data Type
            if (x.type == 'String' || x.type == 'DoubleOrInt32') {
                $scope.search.type = "text";
                $scope.search.val_txt = null;
                if (x.type == 'String') {
                    LoadAutoCompleteField(x);
                }
            }
            else if (x.type == 'Boolean') {
                $scope.search.type = "checkbox";
                $scope.search.val_bool = true;
            }
            else if (x.type == 'DateTime') {
                $scope.search.type = "date";
                $scope.search.val_dat = $scope.today;
            }
            else {
                $scope.search.type = "text";
                $scope.search.val_txt = "";
            }
        }

        // ---------------------------------------------------------------------------------------------------------------------
        // Advanced Search

        // Reset Advanced Search 
        function AdvancedSearch_Reset() {

            // Init (Reset) parameters
            $scope.adv_data.length = 0;
            if (typeof $scope.cv_adv_data.refresh !== "undefined")                      // 1.9.3.0 (2018-5-30)
                $scope.cv_adv_data.refresh();

            $scope.$broadcast('angucomplete-alt:clearInput', 'autoAdvSearch1');

            $scope.advSearch = {
                selParam: {},
                selOpr: {},
                countResult: "",
                type: "text",
                val_txt: null,
                val_bool: true,
                val_dat1: $scope.today,
                val_dat2: $scope.today,
                isLoading: false,                           // 2.0.9.0 (2019-10-18)
                footerMsg: null                             // 2.0.9.0 (2019-10-18)
            };
        };

        $scope.init_advsearch_popup = function () {
            $scope.adv_data = [];
            $scope.cv_adv_data = new wijmo.collections.CollectionView($scope.adv_data);
            if (typeof $scope.cv_adv_data.refresh !== "undefined")                      // 1.9.3.0 (2018-5-30)
                $scope.cv_adv_data.refresh();
            AdvancedSearch_Reset();
        };

        $scope.onClickAddNew = function (p, o, v_txt, v_bool, v_dat1, v_dat2) {

            var type = p.type;
            var field = p.field;
            var oper = o.oper;

            var display_field = p.name;
            var display_oper = o.name;

            var parameter;
            var display_parameter;
            if (type == 'DateTime') {
                if (oper === '?') {
                    // Between
                    var lst = $scope.searchOperators.filter(function (x) {
                        return x.type === "Additional" && x.oper === "and";
                    });
                    var str = lst[0].name;

                    parameter = _service.formatDate(v_dat1, true) + " And " + _service.formatDate(v_dat2, true);
                    display_parameter = _service.formatDate(v_dat1) + " " + str + " " + _service.formatDate(v_dat2);
                }
                else {
                    parameter = _service.formatDate(v_dat1, true);
                    display_parameter = _service.formatDate(v_dat1);
                }
            }
            else if (type == "Boolean") {
                parameter = v_bool;
                display_parameter = v_bool;
            }
            else {

                // Workaround: it cannot bind $scope variable to autocomplete input value
                var el = document.querySelector("input[name=autoAdvSearch1]");
                if (el) {
                    // alert(el.value);
                    v_txt = el.value;
                }

                // For Text Search, "sn" or "nn" allow blank parameter
                if (oper === 'sn' || oper === 'nn') {
                    parameter = " ";    // 1 space
                } else {
                    if (v_txt.length == 0)
                        return;
                    parameter = v_txt;
                    display_parameter = v_txt;
                }
            }

            // Insert data 
            if (type != null && field != null && oper != null) {

                var rec = {
                    type: type,
                    field: field,
                    oper: oper,
                    parameter: parameter,
                    display_field: display_field,
                    display_parameter: display_parameter,
                    display_oper: display_oper
                };

                $scope.adv_data.push(rec);
                if (typeof $scope.cv_adv_data.refresh !== "undefined")                      // 1.9.3.0 (2018-5-30)
                    $scope.cv_adv_data.refresh();
                if (typeof $scope.cv_adv_data.moveCurrentTo !== "undefined")                 // 1.9.3.0 (2018-5-30)
                    $scope.cv_adv_data.moveCurrentTo(rec);

            }

        }

        $scope.onClickRemove = function (x) {
            if (x) {
                var i = $scope.adv_data.lastIndexOf(x);
                if (i > -1) {
                    $scope.adv_data.splice(i, 1);
                    if (typeof $scope.cv_adv_data.refresh !== "undefined")                      // 1.9.3.0 (2018-5-30)
                        $scope.cv_adv_data.refresh();
                }
            }
        }

        $scope.onClickNewSearch = function () {
            AdvancedSearch_Reset();
        };

        $scope.onClickAdvSearchCount = function () {
            if ($scope.adv_data.length > 0) {
                var controller = $scope.currentChild().mvcController;  // $scope.url.controller
                var url = $scope.url.appPath + controller + "/AdvancedSearch_Count";

                $scope.advSearch.isLoading = true;                                               // 2.0.9.0   (2019-10-18)
                $scope.advSearch.footerMsg = _service.loadResourceString("status_LoadingData");  // 2.0.9.0   (2019-10-18)

                var params = { par: $scope.adv_data };

                //if ($rootScope.showAllUsers && ($scope.currFormId === 'sfu_staging')) {     // Extra Parameter for SFU
                //    params['show_all_users'] = $rootScope.showAllUsers;
                //}

                 // Set Extra Parameters
                var form = $scope.findFormbyId($scope.currFormId);
                if (form) {
                    form.advSearchCountExtraParams(params);
                }


                $http({
                    url: url,
                    method: "POST",
                    data:  params ,
                    headers: $scope.tokenHeader
                })
                  .then(function (response) {
                      // ?? not get Server Number Format yet
                      $scope.advSearch.countResult = response.data.count.toLocaleString().replace(/\D\d\d$/, '');
                  }, function (response) {
                      var el = document.querySelector("input[name=lbl_ErrorSearch]");
                      if (el) {
                          $scope.advSearch.countResult = el.value;
                      }
                      // PromptMessageBox(response);

                      $scope.advSearch.isLoading = false; // 2.0.9.0   (2019-10-18)
                      $scope.advSearch.footerMsg = null;  // 2.0.9.0   (2019-10-18)

                  })
                  .finally(function (response) {
                      //// Hide loading spinner whether our call succeeded or failed.
                      //$scope.loading = false;
                      //$scope.loaderStyle = { 'opacity': '0.5', 'background-color': '#fff' };

                      $scope.advSearch.isLoading = false; // 2.0.9.0   (2019-10-18)
                      $scope.advSearch.footerMsg = null;  // 2.0.9.0   (2019-10-18)
                  });
            }
        };

        $scope.onClickAdvSearchShowData = function () {
            if ($scope.adv_data.length > 0) {

                // Start Spinner
                $scope.startSpinner();


                var option = $scope.currFormId ? { formId: $scope.currFormId } : null;
                var controller = $scope.currentChild().mvcController;  // $scope.url.controller
                var url = $scope.url.appPath + controller + "/AdvancedSearch_Data";

                var params = { par: $scope.adv_data, page_num: 1 };

                //if ($rootScope.showAllUsers && ($scope.currFormId === 'sfu_staging')) {     // Extra Parameter for SFU
                //    params['show_all_users'] = $rootScope.showAllUsers;
                //}

                // Set Extra Parameters
                var form = $scope.findFormbyId($scope.currFormId);
                if (form) {
                    form.advSearchShowDataExtraParams(params);
                }


                $http({
                    url: url,
                    method: "POST",
                    data: params,
                    headers: $scope.tokenHeader
                })
                  .then(function (response) {
                      FillMainGrid(response, option);
                  }, function (response) {
                      PromptMessageBox(response);
                  })
                  .finally(function (response) {
                      // Stop Spinner
                      $scope.stopSpinner();
                      $scope.showFooter(1500);
                      AdvancedSearch_Reset();
                  });
            }

            // Clean All items before close.
            // AdvancedSearch_Reset();
        }

        $scope.onChangedField_AdvancedSearch = function (x) {

            // Workaround for 
            $scope.$broadcast('angucomplete-alt:clearInput', 'autoAdvSearch1');

            if (x.type == 'String' || x.type == 'DoubleOrInt32') {
                $scope.advSearch.type = "text";
                $scope.advSearch.val_txt = null;
            }
            else if (x.type == 'Boolean') {
                $scope.advSearch.type = "checkbox";
                $scope.advSearch.val_bool = true;
            }
            else if (x.type == 'DateTime') {
                $scope.advSearch.type = "date";
                $scope.advSearch.val_dat1 = $scope.today;
                $scope.advSearch.val_dat2 = $scope.today;
            }
            else {
                $scope.advSearch.type = "text";
                $scope.advSearch.val_txt = null;
            }

        }

        $scope.onAdvSearchClose = function () {
            // Clean All items before close.
            AdvancedSearch_Reset();
        }

        // ---------------------------------------------------------------------------------------------------------------------
        $scope.onAutoCompleteSearch = function (userInputString, timeoutPromise) {
            return LoadAutoComplete($scope.search.selParam.field, userInputString, timeoutPromise);
        }

        $scope.onAutoCompleteAdvSearch = function (userInputString, timeoutPromise) {
            return LoadAutoComplete($scope.advSearch.selParam.field, userInputString, timeoutPromise);
        }

        //event fires when click on textbox
        $scope.selectedAuto = function (selected) {
            if (selected) {
                $scope.selectedAuto = selected.originalObject;
            }
        }

        $scope.autoInputChanged = function (x) {
            //if (x) {
            //  //  $scope.search.val_txt = x;
            //}
        }

        $scope.onAdvSearchPopUpShown = function (s, e) {
            //if (s) {

            //}
        };

       

        // ---------------------------------------------------------------------------------------------------------------------
        // TransEffectiveDate Message

        // Callup Dialog from Child Scope
        $scope.$on("tranEffDtDlg:show", function (s, e) {

            $scope.transEffDtDlg.event = e.event;           // Change to e.event;

            if (e.effDate != undefined)
                $scope.transEffDtDlg.date = e.effDate;      // Allow to set EffDate
            else
                $scope.transEffDtDlg.date = $scope.today;

            $scope.dialogs.transEffDate.show(true);
        });

        // When Click OK, reply back EffDate to ChildScope
        $scope.onClickEffDateOK = function () {
            $scope.dialogs.transEffDate.hide();
            $rootScope.$broadcast($scope.transEffDtDlg.event, $scope.transEffDtDlg.date);
        }
    
        // ---------------------------------------------------------------------------------------------------------------------
        // Spinner Loader (If browser is IE/Edge: expect IE10 or below as this is some issue for these versions)
      
        $scope.IE_Version = _service.detectIE();             // Check whenever the browser is IE/Edge
        

        $scope.startSpinner = function () {

            if (!$scope.IE_Version || $scope.IE_Version > 10) {

                $.LoadingOverlay("show", {
                    //color: "rgba(232, 232, 232, 0.8)",
                    color: "rgba(0, 0, 0, 0.5)",
                    image: "",
                    fontawesome: "fa fa-spinner fa-pulse  spinner-color",
                    size: "20%",
                    fade: false
                });
            }

            
        };

        $scope.stopSpinner = function () {
            if (!$scope.IE_Version || $scope.IE_Version > 10) {
                $.LoadingOverlay("hide");
            }
            
        };
        
        // ---------------------------------------------------------------------------------------------------------------------
        // Show up Sticker Footer when cursor reach at bottom edge of the browser

        $scope.isBottom = false;
        $scope.delta = 10;
        $scope.clientY;            // Current mouse Position Y 
        //$scope.test = null;
        $scope.onMouseMove = function ($event) {
            if ($event) {
                $scope.clientY = $event.clientY;
                //var height = window.innerHeight;
                //var height = $(window).height();
                
                var height = window.innerHeight || document.documentElement.clientHeight || document.body.clientHeight;

                //$scope.test = "height: " + height + "; y:" + $scope.clientY;

                if (!isNaN($scope.clientY) && !isNaN(height) && $scope.showFooterBar) {
                    if (height - $scope.clientY < $scope.delta) {
                        $scope.isBottom = true;
                    }
                }
            }
        };

        $interval(function () {
            if ($scope.isBottom) {
                $scope.showFooter();
            }
        }, 200);

        $scope.showFooter = function(period) {

            if ($scope.showFooterBar) {
                var navbarHeight = $('#rapid-footer').outerHeight();
                if (navbarHeight > 0) {

                    // Show up Sticker Footer
                    $('#rapid-footer').removeClass('nav-down').addClass('nav-up');
                    //$('#rapid-footer').fadeIn('nav-down').removeClass('nav-down');

                    //var height = window.innerHeight;

                    var height = window.innerHeight || document.documentElement.clientHeight || document.body.clientHeight;
                    var isHide = true;
                    if (!isNaN($scope.clientY) && !isNaN(height)) {
                        if (height - $scope.clientY < navbarHeight) {
                            isHide = false;
                        }
                    }


                    // Hide sticker footer after 1s if mouse position not within shownup sticker footer
                    if (isHide) {

                        var delay = 500;
                        if (period) {
                            delay = period;
                        }

                        $timeout(function () {
                            $('#rapid-footer').removeClass('nav-up').addClass('nav-down');
                            //$('#rapid-footer').fadeOut('nav-down').addClass('nav-down');
                        }, delay);
                        $scope.isBottom = false;
                    }


                }
            }

           
        };

        


}]);


