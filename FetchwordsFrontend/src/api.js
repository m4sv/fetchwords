function performMove(sessionId, revealedCardList){
    var performParams = {
        sessionId: sessionId,
        revealedCards: revealedCardList
    };
    $.post('/api/Session/PerformMove', performParams)
    .done(function(response){
        if(response != null && response.success && response.data != null)
        {
            return response.data;
        }
    })
    .fail(function(){
        connectionFailedModal();
    });
}