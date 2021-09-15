

app.controller('appCtrlPolicyPrintInvoiceTaxInvoice', ['$controller', '$scope', '$compile', '$http', '_service',
    function ($controller, $scope, $compile, $http, _service) {
        $controller('baseCtrlPrintInvoice', { $scope: $scope });


        $scope.dgc = "partial_tax";

        $scope.cvTaxInvoice = [];


      //  $scope.watchField = "cvTaxInvoice.sourceCollection";

        $scope.parent = $scope.$parent.$parent.$parent;  // mainGrid
        $scope.dgSetup = {
            height: "275px",
            selMode: "Row"
        };

        $scope.isEnabled = {
            confirm: false,
            cancel: false
        };

        // -------------------------------------------------------------------------------------------------------

        $scope.master_index_key = "PolicyId";
        $scope.index_key = "TransactionId";

        // ----------------------------------------------------------------------------------------------------------------------
        // Get Data
        $scope.eventGetData = "policyprintinvoicetaxinvoice:getdata";
        $scope.urlGetData = "PolicyPrintInvoiceTaxInvoice/GetData";
        $scope.cvItemsName = "cvTaxInvoice";


        // Update
        $scope.urlUpdate = "PolicyPrintInvoiceTaxInvoice/Update";            


        // ----------------------------------------------------------------------------------------------
        // Run Init Event Listener
        $scope.initEvtListener();
       


}]);

app.controller('appCtrlPolicyPrintInvoiceCreditNote', ['$controller', '$scope', '$compile', function ($controller, $scope, $compile) {
    $controller('baseCtrlPrintInvoice', { $scope: $scope });

    $scope.dgc = "partial_creditnote";

    $scope.cvCreditNote = [];


  //  $scope.watchField = "cvCreditNote.sourceCollection";

    $scope.parent = $scope.$parent.$parent.$parent;  // mainGrid
    $scope.dgSetup = {
        height: "275px",
        selMode: "Row"
    };

    $scope.isEnabled = {
        confirm: false,
        cancel: false
    };

    // ----------------------------------------------------------------------------------------------------------------------
    $scope.master_index_key = "PolicyId";
    $scope.index_key = "TransactionId";


    // ----------------------------------------------------------------------------------------------------------------------
    // Get Data
    $scope.eventGetData = "policyprintinvoicecreditnote:getdata";
    $scope.urlGetData = "PolicyPrintInvoiceCreditNote/GetData";
    $scope.cvItemsName = "cvCreditNote";


    // Update
    $scope.urlUpdate = "PolicyPrintInvoiceCreditNote/Update";


    // ----------------------------------------------------------------------------------------------
    // Run Init Event Listener
    $scope.initEvtListener();

   

}]);