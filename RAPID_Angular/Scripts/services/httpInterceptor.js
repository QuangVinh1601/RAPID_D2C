app.factory('_httpInterceptor', ['$q',  function ($q) {
    var lastRequestTime = new Date();
    return {
        getLastRqtTime: function () {
            return lastRequestTime;
        },
        request: function (request) {
            // 2.0.1.0 (2018-8-15)  exclude Account/CheckAuthTicket  
            if (typeof request.url !== "undefined") {
                if (request.url.indexOf("Account/CheckAuthTicket") < 0) {
                    lastRequestTime = new Date();        // Record Last Request here

                     //console.log(request.url);

                    // 2.1.5.0 (2021-8-30)
                    // Add RequestVerificationToken Header for the following Action which cannot be added by ng-include
                    if (request.url.indexOf("/LoadPartialView") > -1 ||
                        request.url.indexOf("/confirmDialog") > -1 ||
                        request.url.indexOf("/transEffDateDialog") > -1 ||
                        request.url.indexOf("/exportDialog") > -1) {
                        
                        var el = document.querySelector("input[name=__RequestVerificationToken]");
                        if (el) {
                            request.headers["__RequestVerificationToken"] = el.value;
                        }
                    }

                }
            }
            return request;
        },
        response: function (response) {
            // 2.0.1.0 (2018-8-15)  exclude Account/CheckAuthTicket
            if (typeof response.config.url != "undefined") {
                if (response.config.url.indexOf("Account/CheckAuthTicket") < 0) {
                    lastRequestTime = new Date();        // Record Last Request here
                }
            }
            return response;
        },
        responseError: function (response) {
            if (response.status == '500') {

            }
            return $q.reject(response);
        }
    };
}]);


