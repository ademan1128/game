using UnityEngine;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;

public class BattleEventManager : MonoBehaviour
{
    [SerializeField] private BattleComent battleComent;

    private class CommentRequest
    {
        public string message;
        public UniTaskCompletionSource<bool> completion;
        public CommentRequest(string message)
        {
            this.message = message;
            completion = new UniTaskCompletionSource<bool>();
        }
    }

    private Queue<CommentRequest> commentQueue = new Queue<CommentRequest>();

    private bool isProcessing;

    public async UniTask ShowComment(string message)
    {
        var request = new CommentRequest(message);

        commentQueue.Enqueue(request);

        if (!isProcessing)
        {
            ProcessComments().Forget();
        }

        await request.completion.Task;
    }

    private async UniTask ProcessComments()
    {
        isProcessing = true;

        while (commentQueue.Count > 0)
        {
            var request = commentQueue.Dequeue();

            await battleComent.Show(request.message);

            request.completion.TrySetResult(true);
        }

        isProcessing = false;
    }
}