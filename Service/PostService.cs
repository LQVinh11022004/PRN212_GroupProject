using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Repository;
using Repository.Entities;

namespace Service
{
    public class PostService
    {
        private PostRepository _repo;
        public PostService()
        {
            _repo = new PostRepository();
        }

        public List<Post> GetAllPosts()
        {
            return _repo.GetAllPosts();
        }

        public List<Post> GetPendingPosts()
        {
            return _repo.GetPendingPosts();
        }

        public void DeletePost(int postId)
        {
            _repo.DeletePost(postId);
        }
    }
}
