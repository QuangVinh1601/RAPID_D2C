'use strict';

// get reference to app module
var app = angular.module('app', ['wj', 'ngSanitize']);

// Intercept HTTP Request and Reponse and Disable IE ajax request caching
// 1. 
app.config(['$httpProvider', '$compileProvider', function ($httpProvider, $compileProvider) {


    // ----------------------------------------------------------------------------------------------
    // 1.9.7.0 (2018-7-20)    Disable IE ajax request caching issue
    if (!$httpProvider.defaults.headers.get) {
        $httpProvider.defaults.headers.get = {};
    }

    $httpProvider.defaults.headers.get['If-Modified-Since'] = 'Mon, 26 Jul 1997 05:00:00 GMT';
    $httpProvider.defaults.headers.get['Cache-Control'] = 'no-cache';
    //$httpProvider.defaults.headers.get['Pragma'] = 'no-cache';   // 2024-10-22 Pragma (Deprecated Header)


    // ------------------------------------------------------------------------------------------------
    // Intercept HTTP Request and Reponse

    //$compileProvider.debugInfoEnabled(false);
    $httpProvider.interceptors.push('_httpInterceptor');

}]);


// add controller to app module
app.controller('appCtrlHome', ['$scope', '$http', '$interval',  function ($scope, $http, $interval) {

    //function getUrlParameter(name) {
    //    name = name.replace(/[\[]/, '\\[').replace(/[\]]/, '\\]');
    //    var regex = new RegExp('[\\?&]' + name + '=([^&#]*)');
    //    var results = regex.exec(location.search);
    //    return results === null ? '' : decodeURIComponent(results[1].replace(/\+/g, ' '));
    //};


    // 1.9.2.0 (2018-4-20)   Add AntiForgery Token
    // Get Token
    var el = document.querySelector("input[name=__RequestVerificationToken]");
    if (el) {
        var headers = {};
        headers["__RequestVerificationToken"] = el.value;
        $scope.tokenHeader = headers;
    }

    // 2.2.1.0 (2021-11-4)
    $scope.Selected = {
        LoginName: null,
        Password: null,
        AltProvider: false      
    };

    $scope.InValid = false;
    $scope.loginInProgress = false;     // 1.9.5.0 (2018-7-5)

    // 2.1.3.0 (2021-7-1)
    $scope.keyPress = function (event) {
        $scope.InValid = false;    // Reset Invalid Password Message
        var code = event.keyCode;
        if (code == 13) {           // Only Capture ENTER
            $scope.submitLogin();
        }
    };

    // 2.1.3.0 (2021-6-25)
    // 2.1.3.0 (2021-6-30)
    // 2.2.1.0 (2021-11-4)    Bugfix ?provider=alt
    // 2.2.2.0 (2022-1-22)    URL Redirection to Untrusted Site ('Open Redirect') (CWE ID 601)
    $scope.submitLogin = function () {

        if (!$scope.isNullOrWhitespace($scope.Selected.LoginName) &&
            !$scope.isNullOrWhitespace($scope.Selected.Password)) {

            var query_string = window.location.search;
            $scope.Selected.AltProvider = (query_string.toLowerCase().indexOf('provider=alt') > -1);

            var par = "";
            var p1 = document.querySelector("input[name=__Rapid_Par1]");
            var p2 = document.querySelector("input[name=__Rapid_Par2]");
            if (p1 && p2) {
                var d = CryptoJS.AES.decrypt(p1.value, p2.value);
                var p3 = d.toString(CryptoJS.enc.Utf8);
                var jst = JSON.stringify($scope.Selected);
                par = CryptoJS.AES.encrypt(jst, p3).toString();
            }
            var data = {
                Parameter: par
            };

            var url = '../Account/Login';
            $scope.loginInProgress = true;  // 1.9.5.0 (2018-7-5)
            $http({
                method: 'POST',
                url: url,
                headers: $scope.tokenHeader,                    // 1.9.2.0
                data: data
            }).then(function successCallback(response) {
                var data = response.data;
                $scope.InValid = !data.isOK && !data.msg;       // 1.9.6.0 (2018-7-10)
                if (data.isOK) {
                    // 2.2.2.0 (2022-1-22)    URL Redirection to Untrusted Site ('Open Redirect') (CWE ID 601)
                    var url = $scope.sanitizeURL(data.ReturnUrl);
                    if ($scope.isRelativeURL(url)) {
                        window.location = url;
                    }
                } else {
                    $scope.loginInProgress = false; // 1.9.5.0 (2018-7-5)
                    if (data.msg) {
                        $scope.promptMessageBox(data.msg);
                    }
                }
            }, function errorCallback(response) {
                $scope.loginInProgress = false;
                alert("error");
                // console.log(response.data);
                // called asynchronously if an error occurs
                // or server returns response with an error status.
            });
        }

        
    };

    // 2.2.2.0 (2022-1-22)    URL Redirection to Untrusted Site ('Open Redirect') (CWE ID 601)
    $scope.isRelativeURL = function (url) {
        var exp = new RegExp('^(?:[a-z]+:)?//', 'i');
        return !exp.test(url);
    };

    $scope.sanitizeURL = function (url) {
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
    };


    $scope.isNullOrWhitespace = function (input) {
        if (typeof input !== 'string') return true;
        if (typeof input === 'undefined' || input == null) return true;
        return input.replace(/\s/g, '').length < 1;
    }

    // -------------------------------------------------------------------------------------------------------------------
    // 1.9.6.0 (2018-7-10)
    $scope.dlgModel = null;
    $scope.promptMessageBox = function (data) {
        $scope.dlgModel = data;
        $scope.dialogs.confirm.show(true);
    };

    $scope.handleButton1 = function () {
        $scope.dialogs.confirm.hide();
    };

    $scope.handleButton2 = function () {
        $scope.dialogs.confirm.hide();
    };

    // --------------------------------------------------------------------------------------------------------------------
    // 2.0.12.0 (2020-6-5)
    $scope.formPadding = 45.0;

    $interval(function () {
        var w = window,
         d = document,
         e = d.documentElement,
         g = d.getElementsByTagName('body')[0],
         windowWidth = w.innerWidth || e.clientWidth || g.clientWidth,
         windowHeight = w.innerHeight || e.clientHeight || g.clientHeight;


        //    windowHeight = document.documentElement.clientHeight;

        var padding = 45.0;
        if (windowHeight !== undefined) {
            if (windowHeight > 768.0) {
                padding = ((windowHeight - 768.0) / 2.0) + 30.0;
            }
        }

        $scope.formPadding = padding;

    }, 250);

   

}]);
