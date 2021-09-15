app.controller('appCtrlPasswordReset', ['$filter', '$controller', '$rootScope', '$scope', '$http', '$compile', '_service', '_enum', '$interval',
    function ($filter, $controller, $rootScope, $scope, $http, $compile, _service, _enum, $interval) {
        

        if ($scope.$parent) {
            $scope.$parent.setShowSearchBar(false);
            $scope.$parent.setShowFooterBar(false);
        }


        $scope.resetResult = "";

        $scope.pwd = {
            loginName: null,
            oldPassword: null,
            newPassword: null,
            confirmPassword: null
        };

        $scope.reset = {
            isEnabled: false,
            loginName: null,
            reason: null,
            reasonClsName: null,
            loginInfo: "   "
        };

        $scope.response = null;
        $scope.responseClsName = "text-danger";

        // --------------------------------------------------------------------------------------------
        $scope.keyPress = function () {
            $scope.response = null;
        }

        // --------------------------------------------------------------------------------------------
        $scope.getUserInfo = function () {

            $http({
                url: "PasswordReset/GetUserInfo",
                method: "POST",
                headers: $scope.tokenHeader
            })
             .then(function (response) {
                 $scope.reset = response.data;
                 if ($scope.reset) {
                     $scope.pwd.loginName = $scope.reset.loginName;
                 }
             })
             .finally(function (response) {
                 if ($scope.$parent) {
                     $scope.$parent.promptInitMsg(1250);            // Prompt up Reminder Message if exist
                 }

             });
        };

        // --------------------------------------------------------------------------------------------
        // 2.1.3.0 (2021-6-25)
        $scope.isRunning = false;
        $scope.onResetPassword = function () {

            $scope.isRunning = true;

            var par = "";
            var p1 = document.querySelector("input[name=__Rapid_Par1]");
            var p2 = document.querySelector("input[name=__Rapid_Par2]");
            if (p1 && p2) {
                var d = CryptoJS.AES.decrypt(p1.value, p2.value);
                var p3 = d.toString(CryptoJS.enc.Utf8);
                var jst = JSON.stringify($scope.pwd);
                par = CryptoJS.AES.encrypt(jst, p3).toString();
            }
            var data = {
                Parameter: par
            };


            $http({
                url: "PasswordReset/ChangePassword",
                method: "POST",
                headers: $scope.tokenHeader,
                data: data
            })
             .then(function (response) {
                 var data = response.data;
                 if (data.isOK == true) {       // Change Password Succeed
                     $scope.pwd.oldPassword = null;
                     $scope.pwd.newPassword = null;
                     $scope.pwd.confirmPassword = null;
                 }
                 if (data.response) {
                     $scope.response = data.response;
                     $scope.responseClsName = (data.isOK) ? "green-text" : "text-danger";
                 }
                 if (data.reset) {
                     $scope.reset = data.reset;
                 }
                 if (data.dlg) {
                     _service.promptMessageBox(data.dlg);
                 }
             })
             .finally(function (response) {
                 $scope.isRunning = false;
             });

        };

        // --------------------------------------------------------------------------------------------
        // Reload Web Page
        $scope.$on("passwordreset:reloadpage", function (s, e) {
            if (e) {
                window.location.href = e;       // e is url
            }
        });

        // --------------------------------------------------------------------------------------------------------------------
        // 2.1.0 (2020-7-20)
        $scope.formPadding = 0.0;

        $interval(function () {
            var w = window,
             d = document,
             e = d.documentElement,
             g = d.getElementsByTagName('body')[0],
             windowWidth = w.innerWidth || e.clientWidth || g.clientWidth,
             windowHeight = w.innerHeight || e.clientHeight || g.clientHeight;


            //    windowHeight = document.documentElement.clientHeight;

            var padding = 0.0;
            if (windowHeight !== undefined) {
                if (windowHeight > 768.0) {
                    padding = ((windowHeight - 768.0) / 2.0);
                }
            }

            $scope.formPadding = padding;

        }, 250);

        // --------------------------------------------------------------------------------------------
        // Init
        $scope.getUserInfo();

    }]);