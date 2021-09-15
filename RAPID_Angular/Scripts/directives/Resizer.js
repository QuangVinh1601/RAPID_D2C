
angular.module('resize', []).directive('resizer', function ($document) {

    return function ($scope, $element, $attrs) {

        $element.on('mousedown', function (event) {
            event.preventDefault();

            $document.on('mousemove', mousemove);
            $document.on('mouseup', mouseup);
           
        });

        function mousemove(event) {

            if ($attrs.resizer == 'vertical') {
                // Handle vertical resizer
                var x = event.pageX;
                var width =  $($attrs.resizerMain).width()+5;
                if (x >= width*0.8) {
                    x = width * 0.8;
                }
                if (x <= width * 0.2) {
                    x = width * 0.2;
                }
        

                $($attrs.resizerLeft).css({
                    width: x + 0.5 + 'px'
                   
                });


                $element.css({
                    left: $($attrs.resizerRight).position().left -1 + 'px'
                });

                $($attrs.resizerRight).css({
                    width: width - (x + parseInt($attrs.resizerWidth)) + 'px',
                    left: $($attrs.resizerLeft).position().left + (x + 0.5) -1 +'px'
                });


            } else {
                // Handle horizontal resizer
                var y = window.innerHeight - event.pageY;
                
                var c = $($element).position().top
                var x = $($attrs.resizerTop).position().top
                //var gap = c - x;
                // if (c - x > $attrs.resizerMin && c - x < $attrs.resizerMax) {
                //if (c - x < $attrs.resizerMax || $($attrs.resizerTop).height()>c-x) {
                //$element.css({
                //    bottom: y + 'px'
                //});
                if (c - x > $attrs.resizerMin)
                {
                $($attrs.resizerTop).css({
                    height: c - x + 'px'//,
                    //bottom: y + 'px'
                });
                // }
                $element.css({
                    top: event.pageY + 'px'
                });
            }
              //  }
                    //$($attrs.resizerBottom).css({
                    //    height: y + 'px'
                    //});
                
            }
        }

        function mouseup(event) {
            $document.unbind('mousemove', mousemove);
            $document.unbind('mouseup', mouseup);
            if ($attrs.resizer != 'vertical') {

                $element.css({
                    top: $($attrs.resizerBottom).position().top-2 + 'px'
                });
            }

        }
    };
});