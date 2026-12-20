public class RedBlackTree {
    private enum Color { Red, Black }

    private class Node {
        public int Value;
        public Color NodeColor;
        public Node Left, Right, Parent;

        public Node(int value) {
            Value = value;
            NodeColor = Color.Red;
            Left = Right = Parent = null;
        }
    }

    private Node root;
    private Node TNULL;

    public RedBlackTree() {
        TNULL = new Node(0);
        TNULL.NodeColor = Color.Black;
        root = TNULL;
    }

    private void PreorderHelper(Node node) {
        if (node != TNULL) {
            System.Console.Write(node.Value + " ");
            PreorderHelper(node.Left);
            PreorderHelper(node.Right);
        }
    }

    private void InorderHelper(Node node, System.Collections.Generic.List<int> result) {
        if (node != TNULL) {
            InorderHelper(node.Left, result);
            result.Add(node.Value);
            InorderHelper(node.Right, result);
        }
    }

    private void BalanceInsert(Node k) {
        Node u;
        while (k.Parent.NodeColor == Color.Red) {
            if (k.Parent == k.Parent.Parent.Left) {
                u = k.Parent.Parent.Right;
                if (u.NodeColor == Color.Red) {
                    k.Parent.NodeColor = Color.Black;
                    u.NodeColor = Color.Black;
                    k.Parent.Parent.NodeColor = Color.Red;
                    k = k.Parent.Parent;
                } else {
                    if (k == k.Parent.Right) {
                        k = k.Parent;
                        LeftRotate(k);
                    }
                    k.Parent.NodeColor = Color.Black;
                    k.Parent.Parent.NodeColor = Color.Red;
                    RightRotate(k.Parent.Parent);
                }
            } else {
                u = k.Parent.Parent.Left;
                if (u.NodeColor == Color.Red) {
                    k.Parent.NodeColor = Color.Black;
                    u.NodeColor = Color.Black;
                    k.Parent.Parent.NodeColor = Color.Red;
                    k = k.Parent.Parent;
                } else {
                    if (k == k.Parent.Left) {
                        k = k.Parent;
                        RightRotate(k);
                    }
                    k.Parent.NodeColor = Color.Black;
                    k.Parent.Parent.NodeColor = Color.Red;
                    LeftRotate(k.Parent.Parent);
                }
            }
            if (k == root) break;
        }
        root.NodeColor = Color.Black;
    }

    private void LeftRotate(Node x) {
        Node y = x.Right;
        x.Right = y.Left;
        if (y.Left != TNULL) {
            y.Left.Parent = x;
        }
        y.Parent = x.Parent;
        if (x.Parent == null) {
            root = y;
        } else if (x == x.Parent.Left) {
            x.Parent.Left = y;
        } else {
            x.Parent.Right = y;
        }
        y.Left = x;
        x.Parent = y;
    }

    private void RightRotate(Node x) {
        Node y = x.Left;
        x.Left = y.Right;
        if (y.Right != TNULL) {
            y.Right.Parent = x;
        }
        y.Parent = x.Parent;
        if (x.Parent == null) {
            root = y;
        } else if (x == x.Parent.Right) {
            x.Parent.Right = y;
        } else {
            x.Parent.Left = y;
        }
        y.Right = x;
        x.Parent = y;
    }

    public void Insert(int key) {
        Node node = new Node(key);
        node.Parent = null;
        node.Left = TNULL;
        node.Right = TNULL;

        Node y = null;
        Node x = root;

        while (x != TNULL) {
            y = x;
            if (node.Value < x.Value) {
                x = x.Left;
            } else {
                x = x.Right;
            }
        }

        node.Parent = y;
        if (y == null) {
            root = node;
        } else if (node.Value < y.Value) {
            y.Left = node;
        } else {
            y.Right = node;
        }

        if (node.Parent == null) {
            node.NodeColor = Color.Black;
            return;
        }

        if (node.Parent.Parent == null) {
            return;
        }

        BalanceInsert(node);
    }

    private void BalanceDelete(Node x) {
        Node s;
        while (x != root && x.NodeColor == Color.Black) {
            if (x == x.Parent.Left) {
                s = x.Parent.Right;
                if (s.NodeColor == Color.Red) {
                    s.NodeColor = Color.Black;
                    x.Parent.NodeColor = Color.Red;
                    LeftRotate(x.Parent);
                    s = x.Parent.Right;
                }
                if (s.Left.NodeColor == Color.Black && s.Right.NodeColor == Color.Black) {
                    s.NodeColor = Color.Red;
                    x = x.Parent;
                } else {
                    if (s.Right.NodeColor == Color.Black) {
                        s.Left.NodeColor = Color.Black;
                        s.NodeColor = Color.Red;
                        RightRotate(s);
                        s = x.Parent.Right;
                    }
                    s.NodeColor = x.Parent.NodeColor;
                    x.Parent.NodeColor = Color.Black;
                    s.Right.NodeColor = Color.Black;
                    LeftRotate(x.Parent);
                    x = root;
                }
            } else {
                s = x.Parent.Left;
                if (s.NodeColor == Color.Red) {
                    s.NodeColor = Color.Black;
                    x.Parent.NodeColor = Color.Red;
                    RightRotate(x.Parent);
                    s = x.Parent.Left;
                }
                if (s.Right.NodeColor == Color.Black && s.Left.NodeColor == Color.Black) {
                    s.NodeColor = Color.Red;
                    x = x.Parent;
                } else {
                    if (s.Left.NodeColor == Color.Black) {
                        s.Right.NodeColor = Color.Black;
                        s.NodeColor = Color.Red;
                        LeftRotate(s);
                        s = x.Parent.Left;
                    }
                    s.NodeColor = x.Parent.NodeColor;
                    x.Parent.NodeColor = Color.Black;
                    s.Left.NodeColor = Color.Black;
                    RightRotate(x.Parent);
                    x = root;
                }
            }
        }
        x.NodeColor = Color.Black;
    }

    public void Delete(int key) {
        Node z = TNULL;
        Node x, y;
        Node node = root;

        while (node != TNULL) {
            if (node.Value == key) {
                z = node;
            }
            if (node.Value <= key) {
                node = node.Right;
            } else {
                node = node.Left;
            }
        }

        if (z == TNULL) {
            System.Console.WriteLine("Couldn't find key in the tree");
            return;
        }

        y = z;
        Color yOriginalColor = y.NodeColor;
        if (z.Left == TNULL) {
            x = z.Right;
            Transplant(z, z.Right);
        } else if (z.Right == TNULL) {
            x = z.Left;
            Transplant(z, z.Left);
        } else {
            y = Minimum(z.Right);
            yOriginalColor = y.NodeColor;
            x = y.Right;
            if (y.Parent == z) {
                x.Parent = y;
            } else {
                Transplant(y, y.Right);
                y.Right = z.Right;
                y.Right.Parent = y;
            }
            Transplant(z, y);
            y.Left = z.Left;
            y.Left.Parent = y;
            y.NodeColor = z.NodeColor;
        }
        if (yOriginalColor == Color.Black) {
            BalanceDelete(x);
        }
    }

    private void Transplant(Node u, Node v) {
        if (u.Parent == null) {
            root = v;
        } else if (u == u.Parent.Left) {
            u.Parent.Left = v;
        } else {
            u.Parent.Right = v;
        }
        v.Parent = u.Parent;
    }

    private Node Minimum(Node node) {
        while (node.Left != TNULL) {
            node = node.Left;
        }
        return node;
    }

    public bool Search(int k) {
        Node current = root;
        while (current != TNULL) {
            if (current.Value == k) {
                return true;
            }
            current = (k < current.Value) ? current.Left : current.Right;
        }
        return false;
    }

    public System.Collections.Generic.List<int> InOrder() {
        System.Collections.Generic.List<int> result = new System.Collections.Generic.List<int>();
        InorderHelper(root, result);
        return result;
    }

    public void PrintTree() {
        PrintHelper(root, "", true);
    }

    private void PrintHelper(Node root, string indent, bool last) {
        if (root != TNULL) {
            System.Console.Write(indent);
            if (last) {
                System.Console.Write("R----");
                indent += "   ";
            } else {
                System.Console.Write("L----");
                indent += "|  ";
            }
            System.Console.WriteLine(root.Value + " (" + root.NodeColor + ")");
            PrintHelper(root.Left, indent, false);
            PrintHelper(root.Right, indent, true);
        }
    }
}