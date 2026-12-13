using System;
using System.Collections.Generic;
using System.Text;

namespace RecipeModels
{
    public class Comment // Representa um comentário feito por um usuário em uma receita
    {
        public int Id { get; set; } // numero inteiro que leva o id do comentário
        public string Text { get; set; } // texto do comentário feito pelo usuário

        public User User { get; set; } // referência ao usuário que fez o comentário (associação com a classe User)
        public Recipe Recipe { get; set; } // referência à receita à qual o comentário pertence (associação com a classe Recipe)

        public Comment() // construtor padrão
        {
        }

        public Comment(int id, string text) //  construtor com parâmetros
        {
            Id = id; // atribui o valor do parâmetro id à propriedade Id
            Text = text; // atribui o valor do parâmetro text à propriedade Text
        }

        public Comment(int id, string text, User user, Recipe recipe) //    construtor com parâmetros
        {
            Id = id; // atribui o valor do parâmetro id à propriedade Id
            Text = text; // atribui o valor do parâmetro text à propriedade Text
            User = user; // atribui o valor do parâmetro user à propriedade User
            Recipe = recipe; // atribui o valor do parâmetro recipe à propriedade Recipe
        }

        public Comment(int id, string text, User user) //   construtor com parâmetros
        {
            Id = id; // atribui o valor do parâmetro id à propriedade Id
            Text = text; // atribui o valor do parâmetro text à propriedade Text
            User = user; // atribui o valor do parâmetro user à propriedade User
        }
    }
}